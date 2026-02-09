using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Compilation;
using System.Web.Http.Dispatcher;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000014 RID: 20
	internal sealed class WebHostHttpControllerTypeResolver : DefaultHttpControllerTypeResolver
	{
		// Token: 0x0600007F RID: 127 RVA: 0x000044D4 File Offset: 0x000026D4
		public override ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver)
		{
			HttpControllerTypeCacheSerializer serializer = new HttpControllerTypeCacheSerializer();
			List<Type> list = WebHostHttpControllerTypeResolver.ReadTypesFromCache("MS-ApiControllerTypeCache.xml", base.IsControllerTypePredicate, serializer);
			if (list != null)
			{
				return list;
			}
			list = base.GetControllerTypes(assembliesResolver).ToList<Type>();
			WebHostHttpControllerTypeResolver.SaveTypesToCache("MS-ApiControllerTypeCache.xml", list, serializer);
			return list;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004530 File Offset: 0x00002730
		private static List<Type> ReadTypesFromCache(string cacheName, Predicate<Type> predicate, HttpControllerTypeCacheSerializer serializer)
		{
			try
			{
				Stream stream = BuildManager.ReadCachedFile(cacheName);
				if (stream != null)
				{
					using (StreamReader streamReader = new StreamReader(stream))
					{
						ICollection<Type> collection = serializer.DeserializeTypes(streamReader);
						if (collection != null)
						{
							if (collection.All((Type type) => predicate(type)))
							{
								return collection.ToList<Type>();
							}
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000045C0 File Offset: 0x000027C0
		private static void SaveTypesToCache(string cacheName, IEnumerable<Type> matchingTypes, HttpControllerTypeCacheSerializer serializer)
		{
			try
			{
				Stream stream = BuildManager.CreateCachedFile(cacheName);
				if (stream != null)
				{
					using (StreamWriter streamWriter = new StreamWriter(stream))
					{
						serializer.SerializeTypes(matchingTypes, streamWriter);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000013 RID: 19
		private const string TypeCacheName = "MS-ApiControllerTypeCache.xml";
	}
}
