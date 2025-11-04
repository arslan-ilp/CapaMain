using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectBase : FullAuditedAggregateRoot<Guid>
    {
        public virtual int Count { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        protected CapaDefectBase()
        {

        }

        public CapaDefectBase(Guid id, int count, string name)
        {

            Id = id;
            Check.NotNull(name, nameof(name));
            Count = count;
            Name = name;
        }

    }
}