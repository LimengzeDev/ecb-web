using System;

namespace System.Windows.Forms
{
	// Token: 0x02000162 RID: 354
	public class ConvertEventArgs : EventArgs
	{
		// Token: 0x06001034 RID: 4148 RVA: 0x00039442 File Offset: 0x00037642
		public ConvertEventArgs(object value, Type desiredType)
		{
			this.value = value;
			this.desiredType = desiredType;
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00039458 File Offset: 0x00037658
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x00039460 File Offset: 0x00037660
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00039469 File Offset: 0x00037669
		public Type DesiredType
		{
			get
			{
				return this.desiredType;
			}
		}

		// Token: 0x04000880 RID: 2176
		private object value;

		// Token: 0x04000881 RID: 2177
		private Type desiredType;
	}
}
