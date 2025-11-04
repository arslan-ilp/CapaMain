using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace CapaTasks.CapaDefects
{
    public abstract class CapaDefectManagerBase : DomainService
    {
        protected ICapaDefectRepository _capaDefectRepository;

        public CapaDefectManagerBase(ICapaDefectRepository capaDefectRepository)
        {
            _capaDefectRepository = capaDefectRepository;
        }

        public virtual async Task<CapaDefect> CreateAsync(
        int count, string name)
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var capaDefect = new CapaDefect(
             GuidGenerator.Create(),
             count, name
             );

            return await _capaDefectRepository.InsertAsync(capaDefect);
        }

        public virtual async Task<CapaDefect> UpdateAsync(
            Guid id,
            int count, string name, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var capaDefect = await _capaDefectRepository.GetAsync(id);

            capaDefect.Count = count;
            capaDefect.Name = name;

            capaDefect.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _capaDefectRepository.UpdateAsync(capaDefect);
        }

    }
}