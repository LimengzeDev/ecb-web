using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000032 RID: 50
	public abstract class MediaTypeFormatter
	{
		// Token: 0x06000192 RID: 402 RVA: 0x000072FF File Offset: 0x000054FF
		protected MediaTypeFormatter()
		{
			this.SupportedMediaTypes = new MediaTypeFormatter.MediaTypeHeaderValueCollection();
			this.SupportedEncodings = new Collection<Encoding>();
			this.MediaTypeMappings = new Collection<MediaTypeMapping>();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007328 File Offset: 0x00005528
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007346 File Offset: 0x00005546
		public static int MaxHttpCollectionKeys
		{
			get
			{
				if (MediaTypeFormatter._maxHttpCollectionKeys < 0)
				{
					MediaTypeFormatter._maxHttpCollectionKeys = MediaTypeFormatter._defaultMaxHttpCollectionKeys.Value;
				}
				return MediaTypeFormatter._maxHttpCollectionKeys;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				MediaTypeFormatter._maxHttpCollectionKeys = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007369 File Offset: 0x00005569
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007371 File Offset: 0x00005571
		public Collection<MediaTypeHeaderValue> SupportedMediaTypes { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000737A File Offset: 0x0000557A
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00007382 File Offset: 0x00005582
		public Collection<Encoding> SupportedEncodings { get; private set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000738B File Offset: 0x0000558B
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00007393 File Offset: 0x00005593
		public Collection<MediaTypeMapping> MediaTypeMappings { get; private set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000739C File Offset: 0x0000559C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000073A4 File Offset: 0x000055A4
		public IRequiredMemberSelector RequiredMemberSelector { get; set; }

		// Token: 0x0600019D RID: 413 RVA: 0x000073B0 File Offset: 0x000055B0
		public virtual Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			throw Error.NotSupported(Resources.MediaTypeFormatterCannotRead, new object[]
			{
				base.GetType().Name
			});
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000073E0 File Offset: 0x000055E0
		public virtual Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			throw Error.NotSupported(Resources.MediaTypeFormatterCannotWrite, new object[]
			{
				base.GetType().Name
			});
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00007410 File Offset: 0x00005610
		private static bool TryGetDelegatingType(Type interfaceType, ref Type type)
		{
			if (type != null && type.IsInterface && type.IsGenericType && (type.GetInterface(interfaceType.FullName) != null || type.GetGenericTypeDefinition().Equals(interfaceType)))
			{
				type = MediaTypeFormatter.GetOrAddDelegatingType(type);
				return true;
			}
			return false;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000746C File Offset: 0x0000566C
		private static int InitializeDefaultCollectionKeySize()
		{
			bool throwOnError = false;
			Type type = Type.GetType("System.IWellKnownStringEqualityComparer, mscorlib, Version=4.0.0.0, PublicKeyToken=b77a5c561934e089", throwOnError);
			if (type != null)
			{
				return int.MaxValue;
			}
			NameValueCollection appSettings = ConfigurationManager.AppSettings;
			int num;
			if (appSettings == null || !int.TryParse(appSettings["aspnet:MaxHttpCollectionKeys"], out num) || num < 0)
			{
				num = 1000;
			}
			return num;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000074BE File Offset: 0x000056BE
		internal static bool TryGetDelegatingTypeForIEnumerableGenericOrSame(ref Type type)
		{
			return MediaTypeFormatter.TryGetDelegatingType(FormattingUtilities.EnumerableInterfaceGenericType, ref type);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000074CB File Offset: 0x000056CB
		internal static bool TryGetDelegatingTypeForIQueryableGenericOrSame(ref Type type)
		{
			return MediaTypeFormatter.TryGetDelegatingType(FormattingUtilities.QueryableInterfaceGenericType, ref type);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000074D8 File Offset: 0x000056D8
		internal static ConstructorInfo GetTypeRemappingConstructor(Type type)
		{
			ConstructorInfo result;
			MediaTypeFormatter._delegatingEnumerableConstructorCache.TryGetValue(type, out result);
			return result;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007510 File Offset: 0x00005710
		public Encoding SelectCharacterEncoding(HttpContentHeaders contentHeaders)
		{
			Encoding encoding = null;
			if (contentHeaders != null && contentHeaders.ContentType != null)
			{
				string charset = contentHeaders.ContentType.CharSet;
				if (!string.IsNullOrWhiteSpace(charset))
				{
					encoding = this.SupportedEncodings.FirstOrDefault((Encoding enc) => charset.Equals(enc.WebName, StringComparison.OrdinalIgnoreCase));
				}
			}
			if (encoding == null)
			{
				encoding = this.SupportedEncodings.FirstOrDefault<Encoding>();
			}
			if (encoding == null)
			{
				throw Error.InvalidOperation(Resources.MediaTypeFormatterNoEncoding, new object[]
				{
					base.GetType().Name
				});
			}
			return encoding;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000075A4 File Offset: 0x000057A4
		public virtual void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			if (mediaType != null)
			{
				headers.ContentType = mediaType.Clone<MediaTypeHeaderValue>();
			}
			if (headers.ContentType == null)
			{
				MediaTypeHeaderValue mediaTypeHeaderValue = this.SupportedMediaTypes.FirstOrDefault<MediaTypeHeaderValue>();
				if (mediaTypeHeaderValue != null)
				{
					headers.ContentType = mediaTypeHeaderValue.Clone<MediaTypeHeaderValue>();
				}
			}
			if (headers.ContentType != null && headers.ContentType.CharSet == null)
			{
				Encoding encoding = this.SupportedEncodings.FirstOrDefault<Encoding>();
				if (encoding != null)
				{
					headers.ContentType.CharSet = encoding.WebName;
				}
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000763A File Offset: 0x0000583A
		public virtual MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return this;
		}

		// Token: 0x060001A7 RID: 423
		public abstract bool CanReadType(Type type);

		// Token: 0x060001A8 RID: 424
		public abstract bool CanWriteType(Type type);

		// Token: 0x060001A9 RID: 425 RVA: 0x000076F5 File Offset: 0x000058F5
		private static Type GetOrAddDelegatingType(Type type)
		{
			return MediaTypeFormatter._delegatingEnumerableCache.GetOrAdd(type, delegate(Type typeToRemap)
			{
				Type type2;
				if (typeToRemap.GetGenericTypeDefinition().Equals(FormattingUtilities.EnumerableInterfaceGenericType))
				{
					type2 = typeToRemap.GetGenericArguments()[0];
				}
				else
				{
					type2 = typeToRemap.GetInterface(FormattingUtilities.EnumerableInterfaceGenericType.FullName).GetGenericArguments()[0];
				}
				Type type3 = FormattingUtilities.DelegatingEnumerableGenericType.MakeGenericType(new Type[]
				{
					type2
				});
				ConstructorInfo constructor = type3.GetConstructor(new Type[]
				{
					FormattingUtilities.EnumerableInterfaceGenericType.MakeGenericType(new Type[]
					{
						type2
					})
				});
				MediaTypeFormatter._delegatingEnumerableConstructorCache.TryAdd(type3, constructor);
				return type3;
			});
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000771F File Offset: 0x0000591F
		public static object GetDefaultValueForType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (type.IsValueType)
			{
				return Activator.CreateInstance(type);
			}
			return null;
		}

		// Token: 0x0400006E RID: 110
		private const int DefaultMinHttpCollectionKeys = 1;

		// Token: 0x0400006F RID: 111
		private const int DefaultMaxHttpCollectionKeys = 1000;

		// Token: 0x04000070 RID: 112
		private const string IWellKnownComparerTypeName = "System.IWellKnownStringEqualityComparer, mscorlib, Version=4.0.0.0, PublicKeyToken=b77a5c561934e089";

		// Token: 0x04000071 RID: 113
		private static readonly ConcurrentDictionary<Type, Type> _delegatingEnumerableCache = new ConcurrentDictionary<Type, Type>();

		// Token: 0x04000072 RID: 114
		private static ConcurrentDictionary<Type, ConstructorInfo> _delegatingEnumerableConstructorCache = new ConcurrentDictionary<Type, ConstructorInfo>();

		// Token: 0x04000073 RID: 115
		private static Lazy<int> _defaultMaxHttpCollectionKeys = new Lazy<int>(new Func<int>(MediaTypeFormatter.InitializeDefaultCollectionKeySize), true);

		// Token: 0x04000074 RID: 116
		private static int _maxHttpCollectionKeys = -1;

		// Token: 0x02000033 RID: 51
		internal class MediaTypeHeaderValueCollection : Collection<MediaTypeHeaderValue>
		{
			// Token: 0x060001AD RID: 429 RVA: 0x00007778 File Offset: 0x00005978
			protected override void InsertItem(int index, MediaTypeHeaderValue item)
			{
				MediaTypeFormatter.MediaTypeHeaderValueCollection.ValidateMediaType(item);
				base.InsertItem(index, item);
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00007788 File Offset: 0x00005988
			protected override void SetItem(int index, MediaTypeHeaderValue item)
			{
				MediaTypeFormatter.MediaTypeHeaderValueCollection.ValidateMediaType(item);
				base.SetItem(index, item);
			}

			// Token: 0x060001AF RID: 431 RVA: 0x00007798 File Offset: 0x00005998
			private static void ValidateMediaType(MediaTypeHeaderValue item)
			{
				if (item == null)
				{
					throw Error.ArgumentNull("item");
				}
				ParsedMediaTypeHeaderValue parsedMediaTypeHeaderValue = new ParsedMediaTypeHeaderValue(item);
				if (parsedMediaTypeHeaderValue.IsAllMediaRange || parsedMediaTypeHeaderValue.IsSubtypeMediaRange)
				{
					throw Error.Argument("item", Resources.CannotUseMediaRangeForSupportedMediaType, new object[]
					{
						MediaTypeFormatter.MediaTypeHeaderValueCollection._mediaTypeHeaderValueType.Name,
						item.MediaType
					});
				}
			}

			// Token: 0x0400007A RID: 122
			private static readonly Type _mediaTypeHeaderValueType = typeof(MediaTypeHeaderValue);
		}
	}
}
