using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E3 RID: 739
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ParseChildrenAttribute : Attribute
	{
		// Token: 0x0600225C RID: 8796 RVA: 0x00070315 File Offset: 0x0006E515
		public ParseChildrenAttribute() : this(false, null)
		{
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x0007031F File Offset: 0x0006E51F
		public ParseChildrenAttribute(bool childrenAsProperties) : this(childrenAsProperties, null)
		{
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x00070329 File Offset: 0x0006E529
		public ParseChildrenAttribute(Type childControlType) : this(false, null)
		{
			if (childControlType == null)
			{
				throw new ArgumentNullException("childControlType");
			}
			this._childControlType = childControlType;
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x0007034E File Offset: 0x0006E54E
		private ParseChildrenAttribute(bool childrenAsProperties, bool allowChanges) : this(childrenAsProperties, null)
		{
			this._allowChanges = allowChanges;
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x0007035F File Offset: 0x0006E55F
		public ParseChildrenAttribute(bool childrenAsProperties, string defaultProperty)
		{
			this._childrenAsProps = childrenAsProperties;
			if (this._childrenAsProps)
			{
				this._defaultProperty = defaultProperty;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x00070384 File Offset: 0x0006E584
		public Type ChildControlType
		{
			get
			{
				if (this._childControlType == null)
				{
					return typeof(Control);
				}
				return this._childControlType;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x000703A5 File Offset: 0x0006E5A5
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x000703AD File Offset: 0x0006E5AD
		public bool ChildrenAsProperties
		{
			get
			{
				return this._childrenAsProps;
			}
			set
			{
				if (!this._allowChanges)
				{
					throw new NotSupportedException();
				}
				this._childrenAsProps = value;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x000703C4 File Offset: 0x0006E5C4
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x000703DA File Offset: 0x0006E5DA
		public string DefaultProperty
		{
			get
			{
				if (this._defaultProperty == null)
				{
					return string.Empty;
				}
				return this._defaultProperty;
			}
			set
			{
				if (!this._allowChanges)
				{
					throw new NotSupportedException();
				}
				this._defaultProperty = value;
			}
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x000703F4 File Offset: 0x0006E5F4
		public override int GetHashCode()
		{
			if (!this._childrenAsProps)
			{
				return HashCodeCombiner.CombineHashCodes(this._childrenAsProps.GetHashCode(), this._childControlType.GetHashCode());
			}
			return HashCodeCombiner.CombineHashCodes(this._childrenAsProps.GetHashCode(), this.DefaultProperty.GetHashCode());
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00070440 File Offset: 0x0006E640
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ParseChildrenAttribute parseChildrenAttribute = obj as ParseChildrenAttribute;
			if (parseChildrenAttribute == null)
			{
				return false;
			}
			if (!this._childrenAsProps)
			{
				return !parseChildrenAttribute.ChildrenAsProperties && parseChildrenAttribute._childControlType == this._childControlType;
			}
			return parseChildrenAttribute.ChildrenAsProperties && this.DefaultProperty.Equals(parseChildrenAttribute.DefaultProperty);
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x0007049E File Offset: 0x0006E69E
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ParseChildrenAttribute.Default);
		}

		// Token: 0x04001C38 RID: 7224
		public static readonly ParseChildrenAttribute ParseAsChildren = new ParseChildrenAttribute(false, false);

		// Token: 0x04001C39 RID: 7225
		public static readonly ParseChildrenAttribute ParseAsProperties = new ParseChildrenAttribute(true, false);

		// Token: 0x04001C3A RID: 7226
		public static readonly ParseChildrenAttribute Default = ParseChildrenAttribute.ParseAsChildren;

		// Token: 0x04001C3B RID: 7227
		private bool _childrenAsProps;

		// Token: 0x04001C3C RID: 7228
		private string _defaultProperty;

		// Token: 0x04001C3D RID: 7229
		private Type _childControlType;

		// Token: 0x04001C3E RID: 7230
		private bool _allowChanges = true;
	}
}
