using MultiLayerDemo.Domain.Entities;
using System.Collections.Generic;

namespace MultiLayerDemo.Application.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(int id);
    }
}
