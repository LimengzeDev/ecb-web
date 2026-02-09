using System;
using System.IO;
using System.Text;
using Ionic.Zip;

namespace Ionic
{
	// Token: 0x02000013 RID: 19
	internal class TypeCriterion : SelectionCriterion
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003AB4 File Offset: 0x00001CB4
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00003AC4 File Offset: 0x00001CC4
		internal string AttributeString
		{
			get
			{
				return this.ObjectType.ToString();
			}
			set
			{
				if (value.Length != 1 || (value[0] != 'D' && value[0] != 'F'))
				{
					throw new ArgumentException("Specify a single character: either D or F");
				}
				this.ObjectType = value[0];
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003B18 File Offset: 0x00001D18
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("type ").Append(EnumUtil.GetDescription(this.Operator)).Append(" ").Append(this.AttributeString);
			return stringBuilder.ToString();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003B6C File Offset: 0x00001D6C
		internal override bool Evaluate(string filename)
		{
			base.CriterionTrace("TypeCriterion::Evaluate({0})", new object[]
			{
				filename
			});
			bool flag = (this.ObjectType == 'D') ? Directory.Exists(filename) : File.Exists(filename);
			if (this.Operator != ComparisonOperator.EqualTo)
			{
				flag = !flag;
			}
			return flag;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003BC8 File Offset: 0x00001DC8
		internal override bool Evaluate(ZipEntry entry)
		{
			bool flag = (this.ObjectType == 'D') ? entry.IsDirectory : (!entry.IsDirectory);
			if (this.Operator != ComparisonOperator.EqualTo)
			{
				flag = !flag;
			}
			return flag;
		}

		// Token: 0x0400006C RID: 108
		private char ObjectType;

		// Token: 0x0400006D RID: 109
		internal ComparisonOperator Operator;
	}
}
