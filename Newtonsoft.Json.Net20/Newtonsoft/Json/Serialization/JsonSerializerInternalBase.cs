using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000063 RID: 99
	internal abstract class JsonSerializerInternalBase
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00013330 File Offset: 0x00011530
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00013338 File Offset: 0x00011538
		internal JsonSerializer Serializer { get; private set; }

		// Token: 0x060004FB RID: 1275 RVA: 0x00013344 File Offset: 0x00011544
		protected JsonSerializerInternalBase(JsonSerializer serializer)
		{
			ValidationUtils.ArgumentNotNull(serializer, "serializer");
			this.Serializer = serializer;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00013360 File Offset: 0x00011560
		protected ErrorContext GetErrorContext(object currentObject, object member, Exception error)
		{
			if (this._currentErrorContext == null)
			{
				this._currentErrorContext = new ErrorContext(currentObject, member, error);
			}
			if (this._currentErrorContext.Error != error)
			{
				throw new InvalidOperationException("Current error context error is different to requested error.");
			}
			return this._currentErrorContext;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000133A0 File Offset: 0x000115A0
		protected void ClearErrorContext()
		{
			if (this._currentErrorContext == null)
			{
				throw new InvalidOperationException("Could not clear error context. Error context is already null.");
			}
			this._currentErrorContext = null;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000133C0 File Offset: 0x000115C0
		protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, Exception ex)
		{
			ErrorContext errorContext = this.GetErrorContext(currentObject, keyValue, ex);
			contract.InvokeOnError(currentObject, this.Serializer.Context, errorContext);
			if (!errorContext.Handled)
			{
				this.Serializer.OnError(new ErrorEventArgs(currentObject, errorContext));
			}
			return errorContext.Handled;
		}

		// Token: 0x0400019B RID: 411
		private ErrorContext _currentErrorContext;
	}
}
