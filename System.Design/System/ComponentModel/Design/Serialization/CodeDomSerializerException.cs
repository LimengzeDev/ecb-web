using System;
using System.CodeDom;
using System.Runtime.Serialization;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class CodeDomSerializerException : SystemException
	{
		// Token: 0x060011D6 RID: 4566 RVA: 0x0006554F File Offset: 0x0006374F
		public CodeDomSerializerException(string message, CodeLinePragma linePragma) : base(message)
		{
			this.linePragma = linePragma;
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0006555F File Offset: 0x0006375F
		public CodeDomSerializerException(Exception ex, CodeLinePragma linePragma) : base(ex.Message, ex)
		{
			this.linePragma = linePragma;
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00065575 File Offset: 0x00063775
		public CodeDomSerializerException(string message, IDesignerSerializationManager manager) : base(message)
		{
			this.FillLinePragmaFromContext(manager);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00065585 File Offset: 0x00063785
		public CodeDomSerializerException(Exception ex, IDesignerSerializationManager manager) : base(ex.Message, ex)
		{
			this.FillLinePragmaFromContext(manager);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0006559B File Offset: 0x0006379B
		protected CodeDomSerializerException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.linePragma = (CodeLinePragma)info.GetValue("linePragma", typeof(CodeLinePragma));
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x000655C5 File Offset: 0x000637C5
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000655CD File Offset: 0x000637CD
		private void FillLinePragmaFromContext(IDesignerSerializationManager manager)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x000655DD File Offset: 0x000637DD
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("linePragma", this.linePragma);
			base.GetObjectData(info, context);
		}

		// Token: 0x040009DA RID: 2522
		private CodeLinePragma linePragma;
	}
}
