using System;

namespace System.Web.UI
{
	// Token: 0x020002ED RID: 749
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class PersistChildrenAttribute : Attribute
	{
		// Token: 0x060022D1 RID: 8913 RVA: 0x00071A2B File Offset: 0x0006FC2B
		public PersistChildrenAttribute(bool persist)
		{
			this._persist = persist;
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x00071A3A File Offset: 0x0006FC3A
		public PersistChildrenAttribute(bool persist, bool usesCustomPersistence) : this(persist)
		{
			this._usesCustomPersistence = usesCustomPersistence;
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060022D3 RID: 8915 RVA: 0x00071A4A File Offset: 0x0006FC4A
		public bool Persist
		{
			get
			{
				return this._persist;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x00071A52 File Offset: 0x0006FC52
		public bool UsesCustomPersistence
		{
			get
			{
				return !this._persist && this._usesCustomPersistence;
			}
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x00071A64 File Offset: 0x0006FC64
		public override int GetHashCode()
		{
			return this.Persist.GetHashCode();
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x00071A7F File Offset: 0x0006FC7F
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is PersistChildrenAttribute && ((PersistChildrenAttribute)obj).Persist == this._persist);
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x00071AA7 File Offset: 0x0006FCA7
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersistChildrenAttribute.Default);
		}

		// Token: 0x04001C74 RID: 7284
		public static readonly PersistChildrenAttribute Yes = new PersistChildrenAttribute(true);

		// Token: 0x04001C75 RID: 7285
		public static readonly PersistChildrenAttribute No = new PersistChildrenAttribute(false);

		// Token: 0x04001C76 RID: 7286
		public static readonly PersistChildrenAttribute Default = PersistChildrenAttribute.Yes;

		// Token: 0x04001C77 RID: 7287
		private bool _persist;

		// Token: 0x04001C78 RID: 7288
		private bool _usesCustomPersistence;
	}
}
