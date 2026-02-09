using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000121 RID: 289
	public class BindingCompleteEventArgs : CancelEventArgs
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x000176A9 File Offset: 0x000158A9
		public BindingCompleteEventArgs(Binding binding, BindingCompleteState state, BindingCompleteContext context, string errorText, Exception exception, bool cancel) : base(cancel)
		{
			this.binding = binding;
			this.state = state;
			this.context = context;
			this.errorText = ((errorText == null) ? string.Empty : errorText);
			this.exception = exception;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000176E3 File Offset: 0x000158E3
		public BindingCompleteEventArgs(Binding binding, BindingCompleteState state, BindingCompleteContext context, string errorText, Exception exception) : this(binding, state, context, errorText, exception, true)
		{
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000176F3 File Offset: 0x000158F3
		public BindingCompleteEventArgs(Binding binding, BindingCompleteState state, BindingCompleteContext context, string errorText) : this(binding, state, context, errorText, null, true)
		{
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00017702 File Offset: 0x00015902
		public BindingCompleteEventArgs(Binding binding, BindingCompleteState state, BindingCompleteContext context) : this(binding, state, context, string.Empty, null, false)
		{
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00017714 File Offset: 0x00015914
		public Binding Binding
		{
			get
			{
				return this.binding;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0001771C File Offset: 0x0001591C
		public BindingCompleteState BindingCompleteState
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00017724 File Offset: 0x00015924
		public BindingCompleteContext BindingCompleteContext
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0001772C File Offset: 0x0001592C
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00017734 File Offset: 0x00015934
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x040005FF RID: 1535
		private Binding binding;

		// Token: 0x04000600 RID: 1536
		private BindingCompleteState state;

		// Token: 0x04000601 RID: 1537
		private BindingCompleteContext context;

		// Token: 0x04000602 RID: 1538
		private string errorText;

		// Token: 0x04000603 RID: 1539
		private Exception exception;
	}
}
