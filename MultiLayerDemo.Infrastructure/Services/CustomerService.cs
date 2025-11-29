using MultiLayerDemo.Application.Interfaces;
using MultiLayerDemo.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace MultiLayerDemo.Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly List<Customer> _customers;

        public CustomerService()
        {
            // ⭐ Pre-populate some default customers
            _customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "John Doe", Email = "john@example.com" },
                new Customer { Id = 2, Name = "Mary Smith", Email = "mary@example.com" },
                new Customer { Id = 3, Name = "David Johnson", Email = "david@example.com" }
            };
        }

        public List<Customer> GetAll() => _customers;

        public Customer GetById(int id) =>
            _customers.FirstOrDefault(c => c.Id == id);

        public void Add(Customer customer)
        {
            customer.Id = _customers.Max(c => c.Id) + 1;
            _customers.Add(customer);
        }

        public void Update(Customer customer)
        {
            var existing = GetById(customer.Id);
            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Email = customer.Email;
            }
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null)
                _customers.Remove(existing);
        }
    }
}
