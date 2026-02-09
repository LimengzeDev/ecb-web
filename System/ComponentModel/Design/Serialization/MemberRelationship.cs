using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200060F RID: 1551
	public struct MemberRelationship
	{
		// Token: 0x060038CB RID: 14539 RVA: 0x000F1562 File Offset: 0x000EF762
		public MemberRelationship(object owner, MemberDescriptor member)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this._owner = owner;
			this._member = member;
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x060038CC RID: 14540 RVA: 0x000F158E File Offset: 0x000EF78E
		public bool IsEmpty
		{
			get
			{
				return this._owner == null;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x060038CD RID: 14541 RVA: 0x000F1599 File Offset: 0x000EF799
		public MemberDescriptor Member
		{
			get
			{
				return this._member;
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x060038CE RID: 14542 RVA: 0x000F15A1 File Offset: 0x000EF7A1
		public object Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x000F15AC File Offset: 0x000EF7AC
		public override bool Equals(object obj)
		{
			if (!(obj is MemberRelationship))
			{
				return false;
			}
			MemberRelationship memberRelationship = (MemberRelationship)obj;
			return memberRelationship.Owner == this.Owner && memberRelationship.Member == this.Member;
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000F15EA File Offset: 0x000EF7EA
		public override int GetHashCode()
		{
			if (this._owner == null)
			{
				return base.GetHashCode();
			}
			return this._owner.GetHashCode() ^ this._member.GetHashCode();
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000F161C File Offset: 0x000EF81C
		public static bool operator ==(MemberRelationship left, MemberRelationship right)
		{
			return left.Owner == right.Owner && left.Member == right.Member;
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000F1640 File Offset: 0x000EF840
		public static bool operator !=(MemberRelationship left, MemberRelationship right)
		{
			return !(left == right);
		}

		// Token: 0x04002B59 RID: 11097
		private object _owner;

		// Token: 0x04002B5A RID: 11098
		private MemberDescriptor _member;

		// Token: 0x04002B5B RID: 11099
		public static readonly MemberRelationship Empty;
	}
}
