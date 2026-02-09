using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000041 RID: 65
	public class JQueryMvcFormUrlEncodedFormatter : FormUrlEncodedMediaTypeFormatter
	{
		// Token: 0x0600017A RID: 378 RVA: 0x00007793 File Offset: 0x00005993
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return true;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007828 File Offset: 0x00005A28
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (readStream == null)
			{
				throw new ArgumentNullException("readStream");
			}
			if (base.CanReadType(type))
			{
				return base.ReadFromStreamAsync(type, readStream, content, formatterLogger);
			}
			return base.ReadFromStreamAsync(typeof(FormDataCollection), readStream, content, formatterLogger).Then(delegate(object obj)
			{
				FormDataCollection formData = (FormDataCollection)obj;
				object result;
				try
				{
					result = formData.ReadAs(type, string.Empty, this.RequiredMemberSelector, formatterLogger);
				}
				catch (Exception exception)
				{
					if (formatterLogger == null)
					{
						throw;
					}
					formatterLogger.LogError(string.Empty, exception);
					result = MediaTypeFormatter.GetDefaultValueForType(type);
				}
				return result;
			}, default(CancellationToken), false);
		}
	}
}
