using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D7 RID: 1495
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerVerbCollection : CollectionBase
	{
		// Token: 0x06003793 RID: 14227 RVA: 0x000EFD19 File Offset: 0x000EDF19
		public DesignerVerbCollection()
		{
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x000EFD21 File Offset: 0x000EDF21
		public DesignerVerbCollection(DesignerVerb[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000D5B RID: 3419
		public DesignerVerb this[int index]
		{
			get
			{
				return (DesignerVerb)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x000EFD52 File Offset: 0x000EDF52
		public int Add(DesignerVerb value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x000EFD60 File Offset: 0x000EDF60
		public void AddRange(DesignerVerb[] value)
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

		// Token: 0x06003799 RID: 14233 RVA: 0x000EFD94 File Offset: 0x000EDF94
		public void AddRange(DesignerVerbCollection value)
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

		// Token: 0x0600379A RID: 14234 RVA: 0x000EFDD0 File Offset: 0x000EDFD0
		public void Insert(int index, DesignerVerb value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x000EFDDF File Offset: 0x000EDFDF
		public int IndexOf(DesignerVerb value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x000EFDED File Offset: 0x000EDFED
		public bool Contains(DesignerVerb value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x000EFDFB File Offset: 0x000EDFFB
		public void Remove(DesignerVerb value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x000EFE09 File Offset: 0x000EE009
		public void CopyTo(DesignerVerb[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x000EFE18 File Offset: 0x000EE018
		protected override void OnSet(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x000EFE1A File Offset: 0x000EE01A
		protected override void OnInsert(int index, object value)
		{
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x000EFE1C File Offset: 0x000EE01C
		protected override void OnClear()
		{
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x000EFE1E File Offset: 0x000EE01E
		protected override void OnRemove(int index, object value)
		{
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x000EFE20 File Offset: 0x000EE020
		protected override void OnValidate(object value)
		{
		}
	}
}
