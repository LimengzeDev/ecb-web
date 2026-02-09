using System;
using System.Collections;
using System.ComponentModel;

namespace System.Configuration.Install
{
	// Token: 0x02000010 RID: 16
	public class InstallerCollection : CollectionBase
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000471A File Offset: 0x0000291A
		internal InstallerCollection(Installer owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000017 RID: 23
		public Installer this[int index]
		{
			get
			{
				return (Installer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000474B File Offset: 0x0000294B
		public int Add(Installer value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000475C File Offset: 0x0000295C
		public void AddRange(InstallerCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004798 File Offset: 0x00002998
		public void AddRange(Installer[] value)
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

		// Token: 0x0600007A RID: 122 RVA: 0x000047CB File Offset: 0x000029CB
		public bool Contains(Installer value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000047D9 File Offset: 0x000029D9
		public void CopyTo(Installer[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000047E8 File Offset: 0x000029E8
		public int IndexOf(Installer value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000047F6 File Offset: 0x000029F6
		public void Insert(int index, Installer value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004805 File Offset: 0x00002A05
		public void Remove(Installer value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004813 File Offset: 0x00002A13
		protected override void OnInsert(int index, object value)
		{
			if (value == this.owner)
			{
				throw new ArgumentException(Res.GetString("CantAddSelf"));
			}
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)value).parent = this.owner;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000484A File Offset: 0x00002A4A
		protected override void OnRemove(int index, object value)
		{
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)value).parent = null;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004864 File Offset: 0x00002A64
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (newValue == this.owner)
			{
				throw new ArgumentException(Res.GetString("CantAddSelf"));
			}
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)oldValue).parent = null;
			((Installer)newValue).parent = this.owner;
		}

		// Token: 0x040000C2 RID: 194
		private Installer owner;
	}
}
