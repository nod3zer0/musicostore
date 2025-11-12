using Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Models;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly string _imageParentPath;
        private ImageRepository? _imageRepository;

        public UnitOfWork(string imageParentPath)
        {
            _imageParentPath = imageParentPath;
        }

        public IRepository<Image> ImageRepository => _imageRepository ??= new ImageRepository(_imageParentPath);

        public void Commit()
        {
            _imageRepository?.SaveChanges();
        }

        public void Rollback()
        {
            _imageRepository?.DiscardChanges();
        }
    }

}
