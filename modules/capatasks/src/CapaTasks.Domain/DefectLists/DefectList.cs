using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListBase : FullAuditedAggregateRoot<Guid>
    {
        [NotNull]
        public virtual string Name { get; set; }

        public virtual int Count { get; set; }

        protected DefectListBase()
        {

        }

        public DefectListBase(Guid id, string name, int count)
        {

            Id = id;
            Check.NotNull(name, nameof(name));
            Name = name;
            Count = count;
        }

    }
}