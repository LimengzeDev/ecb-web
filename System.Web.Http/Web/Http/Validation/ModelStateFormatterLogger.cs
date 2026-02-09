using System;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation
{
	// Token: 0x020000EF RID: 239
	public class ModelStateFormatterLogger : IFormatterLogger
	{
		// Token: 0x0600060B RID: 1547 RVA: 0x00015BEC File Offset: 0x00013DEC
		public ModelStateFormatterLogger(ModelStateDictionary modelState, string prefix)
		{
			if (modelState == null)
			{
				throw Error.ArgumentNull("modelState");
			}
			this._modelState = modelState;
			this._prefix = prefix;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00015C10 File Offset: 0x00013E10
		public void LogError(string errorPath, string errorMessage)
		{
			if (errorPath == null)
			{
				throw Error.ArgumentNull("errorPath");
			}
			if (errorMessage == null)
			{
				throw Error.ArgumentNull("errorMessage");
			}
			string key = ModelBindingHelper.ConcatenateKeys(this._prefix, errorPath);
			this._modelState.AddModelError(key, errorMessage);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00015C54 File Offset: 0x00013E54
		public void LogError(string errorPath, Exception exception)
		{
			if (errorPath == null)
			{
				throw Error.ArgumentNull("errorPath");
			}
			if (exception == null)
			{
				throw Error.ArgumentNull("exception");
			}
			string key = ModelBindingHelper.ConcatenateKeys(this._prefix, errorPath);
			this._modelState.AddModelError(key, exception);
		}

		// Token: 0x040001DB RID: 475
		private readonly ModelStateDictionary _modelState;

		// Token: 0x040001DC RID: 476
		private readonly string _prefix;
	}
}
