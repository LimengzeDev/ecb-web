using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Data.Design
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class TypedDataSetGeneratorException : DataException
	{
		// Token: 0x0600146D RID: 5229 RVA: 0x000755BC File Offset: 0x000737BC
		protected TypedDataSetGeneratorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			int num = (int)info.GetValue(this.KEY_ARRAYCOUNT, typeof(int));
			if (num > 0)
			{
				this.errorList = new ArrayList();
				for (int i = 0; i < num; i++)
				{
					this.errorList.Add(info.GetValue(this.KEY_ARRAYVALUES + i, typeof(string)));
				}
				return;
			}
			this.errorList = null;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00075653 File Offset: 0x00073853
		public TypedDataSetGeneratorException()
		{
			this.errorList = null;
			base.HResult = -2146232021;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00075683 File Offset: 0x00073883
		public TypedDataSetGeneratorException(string message) : base(message)
		{
			base.HResult = -2146232021;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x000756AD File Offset: 0x000738AD
		public TypedDataSetGeneratorException(string message, Exception innerException) : base(message, innerException)
		{
			base.HResult = -2146232021;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000756D8 File Offset: 0x000738D8
		public TypedDataSetGeneratorException(IList list) : this()
		{
			this.errorList = new ArrayList(list);
			base.HResult = -2146232021;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x000756F7 File Offset: 0x000738F7
		public IList ErrorList
		{
			get
			{
				return this.errorList;
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00075700 File Offset: 0x00073900
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			if (this.errorList != null)
			{
				info.AddValue(this.KEY_ARRAYCOUNT, this.errorList.Count);
				for (int i = 0; i < this.errorList.Count; i++)
				{
					info.AddValue(this.KEY_ARRAYVALUES + i, this.errorList[i].ToString());
				}
				return;
			}
			info.AddValue(this.KEY_ARRAYCOUNT, 0);
		}

		// Token: 0x04000AD7 RID: 2775
		private ArrayList errorList;

		// Token: 0x04000AD8 RID: 2776
		private string KEY_ARRAYCOUNT = "KEY_ARRAYCOUNT";

		// Token: 0x04000AD9 RID: 2777
		private string KEY_ARRAYVALUES = "KEY_ARRAYVALUES";
	}
}
