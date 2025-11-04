using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace CapaTasks.Defects
{
    public abstract class DefectManagerBase : DomainService
    {
        protected IDefectRepository _defectRepository;

        public DefectManagerBase(IDefectRepository defectRepository)
        {
            _defectRepository = defectRepository;
        }

        public virtual async Task<Defect> CreateAsync(
        string name, int count)
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var defect = new Defect(
             GuidGenerator.Create(),
             name, count
             );

            return await _defectRepository.InsertAsync(defect);
        }

        public virtual async Task<Defect> UpdateAsync(
            Guid id,
            string name, int count, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var defect = await _defectRepository.GetAsync(id);

            defect.Name = name;
            defect.Count = count;

            defect.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _defectRepository.UpdateAsync(defect);
        }

    }
}