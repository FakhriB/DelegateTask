using DelegateTask.Exceptions;
using DelegateTask.Models;
using DelegateTask.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace DelegateTask.Services
{
    public class ProductService : IBaseService<Product>
    {
        public delegate bool SearchDelegate(Product product);

        private readonly List<Product> _products = new();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            SearchDelegate search = new SearchDelegate(SearchById);

            Product product = _products.Find(
                delegate (Product p)
                {
                    return search(p);
                });

            if (product == null)
                throw new NotFoundException("Product tapilmadi");

            return product;

            bool SearchById(Product p)
            {
                if (p.Id == id)
                    return true;

                return false;
            }
        }

        public void Delete(int id)
        {
            Product item = GetById(id);
            _products.Remove(item);
        }

        public List<Product> Search(string color)
        {
            SearchDelegate search = new SearchDelegate(SearchByColor);

            List<Product> result = _products.FindAll(
                delegate (Product p)
                {
                    return search(p);
                });

            return result;

            bool SearchByColor(Product p)
            {
                if (p.Color != null)
                {
                    if (p.Color.ToLower() == color.ToLower())
                        return true;
                }

                return false;
            }

        }


    }
}
