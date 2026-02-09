using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A1 RID: 161
	internal abstract class JsonSerializerInternalBase
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x0001B2AC File Offset: 0x000194AC
		protected JsonSerializerInternalBase(JsonSerializer serializer)
		{
			ValidationUtils.ArgumentNotNull(serializer, "serializer");
			this.Serializer = serializer;
			this.TraceWriter = serializer.TraceWriter;
			this._serializing = (base.GetType() == typeof(JsonSerializerInternalWriter));
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0001B2F8 File Offset: 0x000194F8
		internal BidirectionalDictionary<string, object> DefaultReferenceMappings
		{
			get
			{
				if (this._mappings == null)
				{
					this._mappings = new BidirectionalDictionary<string, object>(EqualityComparer<string>.Default, new JsonSerializerInternalBase.ReferenceEqualsEqualityComparer(), "A different value already has the Id '{0}'.", "A different Id has already been assigned for value '{0}'.");
				}
				return this._mappings;
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0001B327 File Offset: 0x00019527
		private ErrorContext GetErrorContext(object currentObject, object member, string path, Exception error)
		{
			if (this._currentErrorContext == null)
			{
				this._currentErrorContext = new ErrorContext(currentObject, member, path, error);
			}
			if (this._currentErrorContext.Error != error)
			{
				throw new InvalidOperationException("Current error context error is different to requested error.");
			}
			return this._currentErrorContext;
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0001B361 File Offset: 0x00019561
		protected void ClearErrorContext()
		{
			if (this._currentErrorContext == null)
			{
				throw new InvalidOperationException("Could not clear error context. Error context is already null.");
			}
			this._currentErrorContext = null;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0001B380 File Offset: 0x00019580
		protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, string path, Exception ex)
		{
			ErrorContext errorContext = this.GetErrorContext(currentObject, keyValue, path, ex);
			if (this.TraceWriter != null && this.TraceWriter.LevelFilter >= TraceLevel.Error && !errorContext.Traced)
			{
				errorContext.Traced = true;
				string text = this._serializing ? "Error serializing" : "Error deserializing";
				if (contract != null)
				{
					text = text + " " + contract.UnderlyingType;
				}
				text = text + ". " + ex.Message;
				if (!(ex is JsonException))
				{
					text = JsonPosition.FormatMessage(lineInfo, path, text);
				}
				this.TraceWriter.Trace(TraceLevel.Error, text, ex);
			}
			if (contract != null)
			{
				contract.InvokeOnError(currentObject, this.Serializer.Context, errorContext);
			}
			if (!errorContext.Handled)
			{
				this.Serializer.OnError(new ErrorEventArgs(currentObject, errorContext));
			}
			return errorContext.Handled;
		}

		// Token: 0x040002AA RID: 682
		private ErrorContext _currentErrorContext;

		// Token: 0x040002AB RID: 683
		private BidirectionalDictionary<string, object> _mappings;

		// Token: 0x040002AC RID: 684
		private bool _serializing;

		// Token: 0x040002AD RID: 685
		internal readonly JsonSerializer Serializer;

		// Token: 0x040002AE RID: 686
		internal readonly ITraceWriter TraceWriter;

		// Token: 0x020000A2 RID: 162
		private class ReferenceEqualsEqualityComparer : IEqualityComparer<object>
		{
			// Token: 0x0600080E RID: 2062 RVA: 0x0001B455 File Offset: 0x00019655
			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return object.ReferenceEquals(x, y);
			}

			// Token: 0x0600080F RID: 2063 RVA: 0x0001B45E File Offset: 0x0001965E
			int IEqualityComparer<object>.GetHashCode(object obj)
			{
				return RuntimeHelpers.GetHashCode(obj);
			}
		}
	}
}
