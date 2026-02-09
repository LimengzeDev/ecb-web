using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Internal;
using System.Net.Http.Properties;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000039 RID: 57
	public class JsonMediaTypeFormatter : MediaTypeFormatter
	{
		// Token: 0x060001DB RID: 475 RVA: 0x00008584 File Offset: 0x00006784
		public JsonMediaTypeFormatter()
		{
			base.SupportedMediaTypes.Add(MediaTypeConstants.ApplicationJsonMediaType);
			base.SupportedMediaTypes.Add(MediaTypeConstants.TextJsonMediaType);
			this._defaultContractResolver = new JsonContractResolver(this);
			this._jsonSerializerSettings = this.CreateDefaultSerializerSettings();
			Collection<Encoding> supportedEncodings = base.SupportedEncodings;
			bool encoderShouldEmitUTF8Identifier = false;
			bool throwOnInvalidBytes = true;
			supportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes));
			Collection<Encoding> supportedEncodings2 = base.SupportedEncodings;
			bool bigEndian = false;
			bool byteOrderMark = true;
			bool throwOnInvalidBytes2 = true;
			supportedEncodings2.Add(new UnicodeEncoding(bigEndian, byteOrderMark, throwOnInvalidBytes2));
			this._requestHeaderMapping = new XmlHttpRequestHeaderMapping();
			base.MediaTypeMappings.Add(this._requestHeaderMapping);
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000863D File Offset: 0x0000683D
		public static MediaTypeHeaderValue DefaultMediaType
		{
			get
			{
				return MediaTypeConstants.ApplicationJsonMediaType;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00008644 File Offset: 0x00006844
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000864C File Offset: 0x0000684C
		public JsonSerializerSettings SerializerSettings
		{
			get
			{
				return this._jsonSerializerSettings;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("value");
				}
				this._jsonSerializerSettings = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00008663 File Offset: 0x00006863
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000866B File Offset: 0x0000686B
		public bool UseDataContractJsonSerializer { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00008674 File Offset: 0x00006874
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000867C File Offset: 0x0000687C
		public bool Indent { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00008685 File Offset: 0x00006885
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000868D File Offset: 0x0000688D
		public int MaxDepth
		{
			get
			{
				return this._maxDepth;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._maxDepth = value;
				this._readerQuotas.MaxDepth = value;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000086C0 File Offset: 0x000068C0
		public JsonSerializerSettings CreateDefaultSerializerSettings()
		{
			return new JsonSerializerSettings
			{
				ContractResolver = this._defaultContractResolver,
				MissingMemberHandling = MissingMemberHandling.Ignore,
				TypeNameHandling = TypeNameHandling.None
			};
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008708 File Offset: 0x00006908
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (this.UseDataContractJsonSerializer)
			{
				DataContractJsonSerializer orAdd = this._dataContractSerializerCache.GetOrAdd(type, delegate(Type t)
				{
					bool throwOnError = false;
					return JsonMediaTypeFormatter.CreateDataContractSerializer(t, throwOnError);
				});
				return orAdd != null;
			}
			return true;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000877C File Offset: 0x0000697C
		public override bool CanWriteType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (this.UseDataContractJsonSerializer)
			{
				MediaTypeFormatter.TryGetDelegatingTypeForIQueryableGenericOrSame(ref type);
				object orAdd = this._dataContractSerializerCache.GetOrAdd(type, delegate(Type t)
				{
					bool throwOnError = false;
					return JsonMediaTypeFormatter.CreateDataContractSerializer(t, throwOnError);
				});
				return orAdd != null;
			}
			return true;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000089BC File Offset: 0x00006BBC
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (readStream == null)
			{
				throw Error.ArgumentNull("readStream");
			}
			return TaskHelpers.RunSynchronously<object>(delegate()
			{
				HttpContentHeaders httpContentHeaders = (content == null) ? null : content.Headers;
				if (httpContentHeaders != null && httpContentHeaders.ContentLength == 0L)
				{
					return MediaTypeFormatter.GetDefaultValueForType(type);
				}
				Encoding encoding = this.SelectCharacterEncoding(httpContentHeaders);
				object result;
				try
				{
					if (this.UseDataContractJsonSerializer)
					{
						DataContractJsonSerializer dataContractSerializer = this.GetDataContractSerializer(type);
						using (XmlReader xmlReader = JsonReaderWriterFactory.CreateJsonReader(new NonClosingDelegatingStream(readStream), encoding, this._readerQuotas, null))
						{
							return dataContractSerializer.ReadObject(xmlReader);
						}
					}
					using (JsonTextReader jsonTextReader = new JsonTextReader(new StreamReader(readStream, encoding))
					{
						CloseInput = false,
						MaxDepth = new int?(this._maxDepth)
					})
					{
						JsonSerializer jsonSerializer = JsonSerializer.Create(this._jsonSerializerSettings);
						if (formatterLogger != null)
						{
							jsonSerializer.Error += delegate(object sender, Newtonsoft.Json.Serialization.ErrorEventArgs e)
							{
								Exception error = e.ErrorContext.Error;
								formatterLogger.LogError(e.ErrorContext.Path, error);
								e.ErrorContext.Handled = true;
							};
						}
						result = jsonSerializer.Deserialize(jsonTextReader, type);
					}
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
			}, default(CancellationToken));
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00008B80 File Offset: 0x00006D80
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (writeStream == null)
			{
				throw Error.ArgumentNull("writeStream");
			}
			if (this.UseDataContractJsonSerializer && this.Indent)
			{
				throw Error.NotSupported(Resources.UnsupportedIndent, new object[]
				{
					typeof(DataContractJsonSerializer)
				});
			}
			return TaskHelpers.RunSynchronously(delegate()
			{
				Encoding encoding = this.SelectCharacterEncoding((content == null) ? null : content.Headers);
				if (!this.UseDataContractJsonSerializer)
				{
					using (JsonTextWriter jsonTextWriter = new JsonTextWriter(new StreamWriter(writeStream, encoding))
					{
						CloseOutput = false
					})
					{
						if (this.Indent)
						{
							jsonTextWriter.Formatting = Newtonsoft.Json.Formatting.Indented;
						}
						JsonSerializer jsonSerializer = JsonSerializer.Create(this._jsonSerializerSettings);
						jsonSerializer.Serialize(jsonTextWriter, value);
						jsonTextWriter.Flush();
						return;
					}
				}
				if (MediaTypeFormatter.TryGetDelegatingTypeForIQueryableGenericOrSame(ref type) && value != null)
				{
					value = MediaTypeFormatter.GetTypeRemappingConstructor(type).Invoke(new object[]
					{
						value
					});
				}
				DataContractJsonSerializer dataContractSerializer = this.GetDataContractSerializer(type);
				bool ownsStream = false;
				using (XmlWriter xmlWriter = JsonReaderWriterFactory.CreateJsonWriter(writeStream, encoding, ownsStream))
				{
					dataContractSerializer.WriteObject(xmlWriter, value);
				}
			}, default(CancellationToken));
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00008C30 File Offset: 0x00006E30
		private static DataContractJsonSerializer CreateDataContractSerializer(Type type, bool throwOnError)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			DataContractJsonSerializer result = null;
			Exception ex = null;
			try
			{
				FormattingUtilities.XsdDataContractExporter.GetRootElementName(type);
				result = new DataContractJsonSerializer(type);
			}
			catch (InvalidDataContractException ex2)
			{
				ex = ex2;
			}
			if (ex != null && throwOnError)
			{
				throw Error.InvalidOperation(ex, Resources.SerializerCannotSerializeType, new object[]
				{
					typeof(DataContractJsonSerializer).Name,
					type.Name
				});
			}
			return result;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008CDC File Offset: 0x00006EDC
		private DataContractJsonSerializer GetDataContractSerializer(Type type)
		{
			DataContractJsonSerializer orAdd = this._dataContractSerializerCache.GetOrAdd(type, delegate(Type t)
			{
				bool throwOnError = true;
				return JsonMediaTypeFormatter.CreateDataContractSerializer(type, throwOnError);
			});
			if (orAdd == null)
			{
				throw Error.InvalidOperation(Resources.SerializerCannotSerializeType, new object[]
				{
					typeof(DataContractJsonSerializer).Name,
					type.Name
				});
			}
			return orAdd;
		}

		// Token: 0x04000086 RID: 134
		private JsonSerializerSettings _jsonSerializerSettings;

		// Token: 0x04000087 RID: 135
		private readonly IContractResolver _defaultContractResolver;

		// Token: 0x04000088 RID: 136
		private int _maxDepth = 256;

		// Token: 0x04000089 RID: 137
		private XmlDictionaryReaderQuotas _readerQuotas = FormattingUtilities.CreateDefaultReaderQuotas();

		// Token: 0x0400008A RID: 138
		private ConcurrentDictionary<Type, DataContractJsonSerializer> _dataContractSerializerCache = new ConcurrentDictionary<Type, DataContractJsonSerializer>();

		// Token: 0x0400008B RID: 139
		private RequestHeaderMapping _requestHeaderMapping;
	}
}
