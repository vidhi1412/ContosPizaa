using ContosPizza.Data;
using ContosPizza.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosPizza.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly PizzaDbContext _context;

    public PizzaController(PizzaDbContext context)
    {
        _context = context;
    }

    // GET all action
    [HttpGet]
    public ActionResult<List<Pizza>> GetAll() =>
        _context.Pizzas.AsNoTracking().ToList();

    // GET by Id action
    [HttpGet("{id}")]
    public ActionResult<Pizza> Get(int id)
    {
        var pizza = _context.Pizzas.AsNoTracking().FirstOrDefault(p => p.Id == id);

        if (pizza == null)
            return NotFound();

        return pizza;
    }

    // POST action
    [HttpPost]
    public IActionResult Create(Pizza pizza)
    {
        _context.Pizzas.Add(pizza);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = pizza.Id }, pizza);
    }

    // PUT action
    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizza pizza)
    {
        if (id != pizza.Id)
            return BadRequest();

        var existingPizza = _context.Pizzas.AsNoTracking().FirstOrDefault(p => p.Id == id);
        if (existingPizza is null)
            return NotFound();

        _context.Pizzas.Update(pizza);
        _context.SaveChanges();

        return NoContent();
    }

    // DELETE action
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var pizza = _context.Pizzas.Find(id);

        if (pizza is null)
            return NotFound();

        _context.Pizzas.Remove(pizza);
        _context.SaveChanges();

        return NoContent();
    }
}
