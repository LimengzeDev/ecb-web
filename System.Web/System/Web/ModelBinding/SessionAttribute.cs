using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000685 RID: 1669
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class SessionAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x060050F6 RID: 20726 RVA: 0x00116FC3 File Offset: 0x001151C3
		// (set) Token: 0x060050F7 RID: 20727 RVA: 0x00116FCB File Offset: 0x001151CB
		public string Name { get; private set; }

		// Token: 0x060050F8 RID: 20728 RVA: 0x00116FD4 File Offset: 0x001151D4
		public SessionAttribute() : this(null)
		{
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x00116FDD File Offset: 0x001151DD
		public SessionAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x00116FEC File Offset: 0x001151EC
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			HttpSessionStateBase session = modelBindingExecutionContext.HttpContext.Session;
			if (session == null)
			{
				return null;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in session)
			{
				string text = (string)obj;
				if (text != null)
				{
					dictionary[text] = session[text];
				}
			}
			return new DictionaryValueProvider<object>(dictionary, CultureInfo.InvariantCulture);
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x00117084 File Offset: 0x00115284
		public override string GetModelName()
		{
			return this.Name;
		}
	}
}
