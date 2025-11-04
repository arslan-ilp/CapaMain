using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace CapaTasks.DefectLists
{
    public abstract class DefectListManagerBase : DomainService
    {
        protected IDefectListRepository _defectListRepository;

        public DefectListManagerBase(IDefectListRepository defectListRepository)
        {
            _defectListRepository = defectListRepository;
        }

        public virtual async Task<DefectList> CreateAsync(
        string name, int count)
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var defectList = new DefectList(
             GuidGenerator.Create(),
             name, count
             );

            return await _defectListRepository.InsertAsync(defectList);
        }

        public virtual async Task<DefectList> UpdateAsync(
            Guid id,
            string name, int count, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var defectList = await _defectListRepository.GetAsync(id);

            defectList.Name = name;
            defectList.Count = count;

            defectList.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _defectListRepository.UpdateAsync(defectList);
        }

    }
}