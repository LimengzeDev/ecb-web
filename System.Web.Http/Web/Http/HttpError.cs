using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Http
{
	// Token: 0x0200003D RID: 61
	[XmlRoot("Error")]
	public sealed class HttpError : Dictionary<string, object>, IXmlSerializable
	{
		// Token: 0x06000169 RID: 361 RVA: 0x000073F5 File Offset: 0x000055F5
		public HttpError()
		{
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000073FD File Offset: 0x000055FD
		public HttpError(string message)
		{
			if (message == null)
			{
				throw Error.ArgumentNull("message");
			}
			this.Message = message;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000741C File Offset: 0x0000561C
		public HttpError(Exception exception, bool includeErrorDetail)
		{
			if (exception == null)
			{
				throw Error.ArgumentNull("exception");
			}
			this.Message = SRResources.ErrorOccurred;
			if (includeErrorDetail)
			{
				base.Add("ExceptionMessage", exception.Message);
				base.Add("ExceptionType", exception.GetType().FullName);
				base.Add("StackTrace", exception.StackTrace);
				if (exception.InnerException != null)
				{
					base.Add("InnerException", new HttpError(exception.InnerException, includeErrorDetail));
				}
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000074E4 File Offset: 0x000056E4
		public HttpError(ModelStateDictionary modelState, bool includeErrorDetail)
		{
			if (modelState == null)
			{
				throw Error.ArgumentNull("modelState");
			}
			if (modelState.IsValid)
			{
				throw Error.Argument("modelState", SRResources.ValidModelState, new object[0]);
			}
			this.Message = SRResources.BadRequest;
			HttpError httpError = new HttpError();
			foreach (KeyValuePair<string, ModelState> keyValuePair in modelState)
			{
				string key = keyValuePair.Key;
				ModelErrorCollection errors = keyValuePair.Value.Errors;
				if (errors != null && errors.Count > 0)
				{
					IEnumerable<string> value = errors.Select(delegate(ModelError error)
					{
						if (includeErrorDetail && error.Exception != null)
						{
							return error.Exception.Message;
						}
						if (!string.IsNullOrEmpty(error.ErrorMessage))
						{
							return error.ErrorMessage;
						}
						return SRResources.ErrorOccurred;
					}).ToArray<string>();
					httpError.Add(key, value);
				}
			}
			base.Add("ModelState", httpError);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000075D8 File Offset: 0x000057D8
		internal HttpError(string message, string messageDetail) : this(message)
		{
			if (messageDetail == null)
			{
				throw Error.ArgumentNull("message");
			}
			base.Add("MessageDetail", messageDetail);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600016E RID: 366 RVA: 0x000075FB File Offset: 0x000057FB
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000761C File Offset: 0x0000581C
		public string Message
		{
			get
			{
				if (base.ContainsKey("Message"))
				{
					return base["Message"] as string;
				}
				return null;
			}
			set
			{
				base["Message"] = value;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000762A File Offset: 0x0000582A
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007630 File Offset: 0x00005830
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			if (reader.IsEmptyElement)
			{
				reader.Read();
				return;
			}
			reader.ReadStartElement();
			while (reader.NodeType != XmlNodeType.EndElement)
			{
				string key = XmlConvert.DecodeName(reader.LocalName);
				string value = reader.ReadInnerXml();
				base.Add(key, value);
				reader.MoveToContent();
			}
			reader.ReadEndElement();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007688 File Offset: 0x00005888
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			foreach (KeyValuePair<string, object> keyValuePair in this)
			{
				string key = keyValuePair.Key;
				object value = keyValuePair.Value;
				writer.WriteStartElement(XmlConvert.EncodeLocalName(key));
				if (value != null)
				{
					HttpError httpError = value as HttpError;
					if (httpError == null)
					{
						writer.WriteValue(value);
					}
					else
					{
						((IXmlSerializable)httpError).WriteXml(writer);
					}
				}
				writer.WriteEndElement();
			}
		}

		// Token: 0x04000069 RID: 105
		private const string MessageKey = "Message";

		// Token: 0x0400006A RID: 106
		private const string MessageDetailKey = "MessageDetail";

		// Token: 0x0400006B RID: 107
		private const string ModelStateKey = "ModelState";

		// Token: 0x0400006C RID: 108
		private const string ExceptionMessageKey = "ExceptionMessage";

		// Token: 0x0400006D RID: 109
		private const string ExceptionTypeKey = "ExceptionType";

		// Token: 0x0400006E RID: 110
		private const string StackTraceKey = "StackTrace";

		// Token: 0x0400006F RID: 111
		private const string InnerExceptionKey = "InnerException";
	}
}
