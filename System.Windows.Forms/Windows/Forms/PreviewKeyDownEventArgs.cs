using System;

namespace System.Windows.Forms
{
	// Token: 0x02000313 RID: 787
	public class PreviewKeyDownEventArgs : EventArgs
	{
		// Token: 0x06002FA6 RID: 12198 RVA: 0x000DB50A File Offset: 0x000D970A
		public PreviewKeyDownEventArgs(Keys keyData)
		{
			this._keyData = keyData;
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x000DB519 File Offset: 0x000D9719
		public bool Alt
		{
			get
			{
				return (this._keyData & Keys.Alt) == Keys.Alt;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x000DB52E File Offset: 0x000D972E
		public bool Control
		{
			get
			{
				return (this._keyData & Keys.Control) == Keys.Control;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x000DB544 File Offset: 0x000D9744
		public Keys KeyCode
		{
			get
			{
				Keys keys = this._keyData & Keys.KeyCode;
				if (!Enum.IsDefined(typeof(Keys), (int)keys))
				{
					return Keys.None;
				}
				return keys;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x000DB578 File Offset: 0x000D9778
		public int KeyValue
		{
			get
			{
				return (int)(this._keyData & Keys.KeyCode);
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000DB586 File Offset: 0x000D9786
		public Keys KeyData
		{
			get
			{
				return this._keyData;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x000DB58E File Offset: 0x000D978E
		public Keys Modifiers
		{
			get
			{
				return this._keyData & Keys.Modifiers;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x000DB59C File Offset: 0x000D979C
		public bool Shift
		{
			get
			{
				return (this._keyData & Keys.Shift) == Keys.Shift;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x000DB5B1 File Offset: 0x000D97B1
		// (set) Token: 0x06002FAF RID: 12207 RVA: 0x000DB5B9 File Offset: 0x000D97B9
		public bool IsInputKey
		{
			get
			{
				return this._isInputKey;
			}
			set
			{
				this._isInputKey = value;
			}
		}

		// Token: 0x04001D9D RID: 7581
		private readonly Keys _keyData;

		// Token: 0x04001D9E RID: 7582
		private bool _isInputKey;
	}
}
