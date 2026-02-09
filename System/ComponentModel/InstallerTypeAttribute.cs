using System;

namespace System.ComponentModel
{
	// Token: 0x0200056A RID: 1386
	[AttributeUsage(AttributeTargets.Class)]
	public class InstallerTypeAttribute : Attribute
	{
		// Token: 0x060033AA RID: 13226 RVA: 0x000E3553 File Offset: 0x000E1753
		public InstallerTypeAttribute(Type installerType)
		{
			this._typeName = installerType.AssemblyQualifiedName;
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000E3567 File Offset: 0x000E1767
		public InstallerTypeAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060033AC RID: 13228 RVA: 0x000E3576 File Offset: 0x000E1776
		public virtual Type InstallerType
		{
			get
			{
				return Type.GetType(this._typeName);
			}
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x000E3584 File Offset: 0x000E1784
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			InstallerTypeAttribute installerTypeAttribute = obj as InstallerTypeAttribute;
			return installerTypeAttribute != null && installerTypeAttribute._typeName == this._typeName;
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x000E35B4 File Offset: 0x000E17B4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040029A2 RID: 10658
		private string _typeName;
	}
}
