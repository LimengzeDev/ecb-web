using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	// Token: 0x0200001B RID: 27
	internal class ModelValidatorCache : IModelValidatorCache, IDisposable
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00004881 File Offset: 0x00002A81
		public ModelValidatorCache(Lazy<IEnumerable<ModelValidatorProvider>> validatorProviders)
		{
			this._validatorProviders = validatorProviders;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000048A8 File Offset: 0x00002AA8
		public IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata)
		{
			Type item = metadata.ContainerType ?? metadata.ModelType;
			Tuple<Type, string> tuple = Tuple.Create<Type, string>(item, metadata.PropertyName);
			ModelValidator[] array;
			if (!this.TryGetValue(tuple, out array))
			{
				this._cacheLock.EnterWriteLock();
				try
				{
					if (!this._validatorCache.TryGetValue(tuple, out array))
					{
						array = metadata.GetValidators(this._validatorProviders.Value).ToArray<ModelValidator>();
						this._validatorCache.Add(tuple, array);
					}
				}
				finally
				{
					this._cacheLock.ExitWriteLock();
				}
			}
			return array;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000493C File Offset: 0x00002B3C
		internal bool TryGetValue(Tuple<Type, string> cacheKey, out ModelValidator[] validators)
		{
			if (this._cacheLock.TryEnterReadLock(0))
			{
				try
				{
					return this._validatorCache.TryGetValue(cacheKey, out validators);
				}
				finally
				{
					this._cacheLock.ExitReadLock();
				}
			}
			validators = null;
			return false;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000498C File Offset: 0x00002B8C
		void IDisposable.Dispose()
		{
			this._cacheLock.Dispose();
		}

		// Token: 0x04000020 RID: 32
		private ReaderWriterLockSlim _cacheLock = new ReaderWriterLockSlim();

		// Token: 0x04000021 RID: 33
		private Dictionary<Tuple<Type, string>, ModelValidator[]> _validatorCache = new Dictionary<Tuple<Type, string>, ModelValidator[]>();

		// Token: 0x04000022 RID: 34
		private Lazy<IEnumerable<ModelValidatorProvider>> _validatorProviders;
	}
}
