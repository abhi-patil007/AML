using Aml.Api.Data;
using Aml.Api.Models;
using Aml.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aml.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AmlDbContext _db;
    private readonly KafkaProducerService _kafkaProducer;
    private readonly RedisVelocityService _velocity;

    public TransactionsController(AmlDbContext db, RedisVelocityService velocity, KafkaProducerService kafkaProducer)
    {
        _db = db;
        _velocity = velocity;
        _kafkaProducer = kafkaProducer;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetAll()
    {
        var items = await _db.Transactions
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(50)
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create(Transaction tx)
    {
        tx.Id = Guid.NewGuid();
        tx.CreatedAtUtc = DateTime.UtcNow;

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
        await _kafkaProducer.PublishTransactionAsync(tx.AccountId, tx);
        var velocity = await _velocity.RecordAndEvaluateAsync(tx.AccountId, tx.Id, tx.Amount);

        return CreatedAtAction(nameof(GetAll), new { id = tx.Id }, new
        {
            transaction = tx,
            velocity
        });
    }
}