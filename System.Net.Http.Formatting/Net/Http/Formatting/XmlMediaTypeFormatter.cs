using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Internal;
using System.Net.Http.Properties;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Xml;
using System.Xml.Serialization;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000046 RID: 70
	public class XmlMediaTypeFormatter : MediaTypeFormatter
	{
		// Token: 0x06000239 RID: 569 RVA: 0x000098A8 File Offset: 0x00007AA8
		public XmlMediaTypeFormatter()
		{
			base.SupportedMediaTypes.Add(MediaTypeConstants.ApplicationXmlMediaType);
			base.SupportedMediaTypes.Add(MediaTypeConstants.TextXmlMediaType);
			Collection<Encoding> supportedEncodings = base.SupportedEncodings;
			bool encoderShouldEmitUTF8Identifier = false;
			bool throwOnInvalidBytes = true;
			supportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes));
			Collection<Encoding> supportedEncodings2 = base.SupportedEncodings;
			bool bigEndian = false;
			bool byteOrderMark = true;
			bool throwOnInvalidBytes2 = true;
			supportedEncodings2.Add(new UnicodeEncoding(bigEndian, byteOrderMark, throwOnInvalidBytes2));
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009922 File Offset: 0x00007B22
		public static MediaTypeHeaderValue DefaultMediaType
		{
			get
			{
				return MediaTypeConstants.ApplicationXmlMediaType;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00009929 File Offset: 0x00007B29
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00009931 File Offset: 0x00007B31
		[DefaultValue(false)]
		public bool UseXmlSerializer { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000993A File Offset: 0x00007B3A
		// (set) Token: 0x0600023E RID: 574 RVA: 0x00009942 File Offset: 0x00007B42
		public bool Indent { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000994B File Offset: 0x00007B4B
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00009958 File Offset: 0x00007B58
		public int MaxDepth
		{
			get
			{
				return this._readerQuotas.MaxDepth;
			}
			set
			{
				if (value < 1)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
				}
				this._readerQuotas.MaxDepth = value;
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00009981 File Offset: 0x00007B81
		public void SetSerializer(Type type, XmlObjectSerializer serializer)
		{
			this.VerifyAndSetSerializer(type, serializer);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000998B File Offset: 0x00007B8B
		public void SetSerializer<T>(XmlObjectSerializer serializer)
		{
			this.SetSerializer(typeof(T), serializer);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000999E File Offset: 0x00007B9E
		public void SetSerializer(Type type, XmlSerializer serializer)
		{
			this.VerifyAndSetSerializer(type, serializer);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000099A8 File Offset: 0x00007BA8
		public void SetSerializer<T>(XmlSerializer serializer)
		{
			this.SetSerializer(typeof(T), serializer);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000099BC File Offset: 0x00007BBC
		public bool RemoveSerializer(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			object obj;
			return this._serializerCache.TryRemove(type, out obj);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00009A04 File Offset: 0x00007C04
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			object orAdd = this._serializerCache.GetOrAdd(type, delegate(Type t)
			{
				bool throwOnError = false;
				return this.CreateDefaultSerializer(t, throwOnError);
			});
			return orAdd != null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00009A60 File Offset: 0x00007C60
		public override bool CanWriteType(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (this.UseXmlSerializer)
			{
				MediaTypeFormatter.TryGetDelegatingTypeForIEnumerableGenericOrSame(ref type);
			}
			else
			{
				MediaTypeFormatter.TryGetDelegatingTypeForIQueryableGenericOrSame(ref type);
			}
			object orAdd = this._serializerCache.GetOrAdd(type, delegate(Type t)
			{
				bool throwOnError = false;
				return this.CreateDefaultSerializer(t, throwOnError);
			});
			return orAdd != null;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00009BD4 File Offset: 0x00007DD4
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
				object serializerForType = this.GetSerializerForType(type);
				object result;
				try
				{
					using (XmlReader xmlReader = XmlDictionaryReader.CreateTextReader(new NonClosingDelegatingStream(readStream), encoding, this._readerQuotas, null))
					{
						XmlSerializer xmlSerializer = serializerForType as XmlSerializer;
						if (xmlSerializer != null)
						{
							result = xmlSerializer.Deserialize(xmlReader);
						}
						else
						{
							XmlObjectSerializer xmlObjectSerializer = (XmlObjectSerializer)serializerForType;
							result = xmlObjectSerializer.ReadObject(xmlReader);
						}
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

		// Token: 0x06000249 RID: 585 RVA: 0x00009D90 File Offset: 0x00007F90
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
			return TaskHelpers.RunSynchronously(delegate()
			{
				bool flag;
				if (this.UseXmlSerializer)
				{
					flag = MediaTypeFormatter.TryGetDelegatingTypeForIEnumerableGenericOrSame(ref type);
				}
				else
				{
					flag = MediaTypeFormatter.TryGetDelegatingTypeForIQueryableGenericOrSame(ref type);
				}
				if (flag && value != null)
				{
					value = MediaTypeFormatter.GetTypeRemappingConstructor(type).Invoke(new object[]
					{
						value
					});
				}
				Encoding encoding = this.SelectCharacterEncoding((content != null) ? content.Headers : null);
				XmlWriterSettings settings = new XmlWriterSettings
				{
					OmitXmlDeclaration = true,
					Indent = this.Indent,
					Encoding = encoding,
					CloseOutput = false
				};
				object serializerForType = this.GetSerializerForType(type);
				using (XmlWriter xmlWriter = XmlWriter.Create(writeStream, settings))
				{
					XmlSerializer xmlSerializer = serializerForType as XmlSerializer;
					if (xmlSerializer != null)
					{
						xmlSerializer.Serialize(xmlWriter, value);
					}
					else
					{
						XmlObjectSerializer xmlObjectSerializer = (XmlObjectSerializer)serializerForType;
						xmlObjectSerializer.WriteObject(xmlWriter, value);
					}
				}
			}, default(CancellationToken));
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00009E10 File Offset: 0x00008010
		private object CreateDefaultSerializer(Type type, bool throwOnError)
		{
			Exception ex = null;
			object result = null;
			try
			{
				if (this.UseXmlSerializer)
				{
					result = new XmlSerializer(type);
				}
				else
				{
					FormattingUtilities.XsdDataContractExporter.GetRootElementName(type);
					result = new DataContractSerializer(type);
				}
			}
			catch (InvalidOperationException ex2)
			{
				ex = ex2;
			}
			catch (NotSupportedException ex3)
			{
				ex = ex3;
			}
			catch (InvalidDataContractException ex4)
			{
				ex = ex4;
			}
			if (ex != null && throwOnError)
			{
				throw Error.InvalidOperation(ex, Resources.SerializerCannotSerializeType, new object[]
				{
					this.UseXmlSerializer ? typeof(XmlSerializer).Name : typeof(DataContractSerializer).Name,
					type.Name
				});
			}
			return result;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009ED4 File Offset: 0x000080D4
		private void VerifyAndSetSerializer(Type type, object serializer)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (serializer == null)
			{
				throw Error.ArgumentNull("serializer");
			}
			this.SetSerializerInternal(type, serializer);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00009F10 File Offset: 0x00008110
		private void SetSerializerInternal(Type type, object serializer)
		{
			this._serializerCache.AddOrUpdate(type, serializer, (Type key, object value) => serializer);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00009F64 File Offset: 0x00008164
		private object GetSerializerForType(Type type)
		{
			object orAdd = this._serializerCache.GetOrAdd(type, delegate(Type t)
			{
				bool throwOnError = true;
				return this.CreateDefaultSerializer(t, throwOnError);
			});
			if (orAdd == null)
			{
				throw Error.InvalidOperation(Resources.SerializerCannotSerializeType, new object[]
				{
					this.UseXmlSerializer ? typeof(XmlSerializer).Name : typeof(DataContractSerializer).Name,
					type.Name
				});
			}
			return orAdd;
		}

		// Token: 0x040000B3 RID: 179
		private ConcurrentDictionary<Type, object> _serializerCache = new ConcurrentDictionary<Type, object>();

		// Token: 0x040000B4 RID: 180
		private XmlDictionaryReaderQuotas _readerQuotas = FormattingUtilities.CreateDefaultReaderQuotas();
	}
}
