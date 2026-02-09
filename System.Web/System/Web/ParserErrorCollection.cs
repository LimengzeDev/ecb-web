using System;
using System.Collections;

namespace System.Web
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public sealed class ParserErrorCollection : CollectionBase
	{
		// Token: 0x06000A13 RID: 2579 RVA: 0x000171F2 File Offset: 0x000153F2
		public ParserErrorCollection()
		{
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000171FA File Offset: 0x000153FA
		public ParserErrorCollection(ParserError[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170003EE RID: 1006
		public ParserError this[int index]
		{
			get
			{
				return (ParserError)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(ParserError value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0001723C File Offset: 0x0001543C
		public void AddRange(ParserError[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00017270 File Offset: 0x00015470
		public void AddRange(ParserErrorCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (object obj in value)
			{
				ParserError value2 = (ParserError)obj;
				this.Add(value2);
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(ParserError value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(ParserError[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(ParserError value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, ParserError value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0001730E File Offset: 0x0001550E
		public void Remove(ParserError value)
		{
			base.List.Remove(value);
		}
	}
}
