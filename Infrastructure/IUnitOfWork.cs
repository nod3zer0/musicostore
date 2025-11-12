using Infrastructure.Models;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;

namespace Infrastructure
{
    public interface IUnitOfWork
    {
        IRepository<Image> ImageRepository { get; }

        void Commit();
        void Rollback();
    }
}

