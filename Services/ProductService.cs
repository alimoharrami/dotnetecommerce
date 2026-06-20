using ecommerceAuth.Models;
using ecommerceAuth.Data;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace ecommerceAuth.services;

public class ProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAll()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task Add(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }

    public async Task<Product?> GetById(int id)
    {
        return await _context.Products
        .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task Update(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if(product is null)
            return;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}