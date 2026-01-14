using Infrastructure.Models;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;

namespace Infrastructure
{
    public interface IUnitOfWork
    {
        IRepository<Image> ImageRepository { get; }

        Task Commit(CancellationToken ct = default);
        void Rollback();
    }
}

