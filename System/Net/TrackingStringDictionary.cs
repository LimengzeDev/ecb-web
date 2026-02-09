using System;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x02000228 RID: 552
	internal class TrackingStringDictionary : StringDictionary
	{
		// Token: 0x0600144C RID: 5196 RVA: 0x0006B6B4 File Offset: 0x000698B4
		internal TrackingStringDictionary() : this(false)
		{
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0006B6BD File Offset: 0x000698BD
		internal TrackingStringDictionary(bool isReadOnly)
		{
			this.isReadOnly = isReadOnly;
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x0006B6CC File Offset: 0x000698CC
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x0006B6D4 File Offset: 0x000698D4
		internal bool IsChanged
		{
			get
			{
				return this.isChanged;
			}
			set
			{
				this.isChanged = value;
			}
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0006B6DD File Offset: 0x000698DD
		public override void Add(string key, string value)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Add(key, value);
			this.isChanged = true;
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0006B706 File Offset: 0x00069906
		public override void Clear()
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Clear();
			this.isChanged = true;
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0006B72D File Offset: 0x0006992D
		public override void Remove(string key)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Remove(key);
			this.isChanged = true;
		}

		// Token: 0x1700043B RID: 1083
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				if (this.isReadOnly)
				{
					throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
				}
				base[key] = value;
				this.isChanged = true;
			}
		}

		// Token: 0x04001610 RID: 5648
		private bool isChanged;

		// Token: 0x04001611 RID: 5649
		private bool isReadOnly;
	}
}
