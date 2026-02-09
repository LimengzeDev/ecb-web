using System;
using System.Collections.Generic;

namespace XingeApp
{
	// Token: 0x02000002 RID: 2
	public class ClickAction
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void setActionType(int actionType)
		{
			this.m_actionType = actionType;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205A File Offset: 0x0000025A
		public void setActivity(string activity)
		{
			this.m_activity = activity;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002064 File Offset: 0x00000264
		public void setUrl(string url)
		{
			this.m_url = url;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000206E File Offset: 0x0000026E
		public void setConfirmUrl(int confirmUrl)
		{
			this.m_confirmUrl = confirmUrl;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002078 File Offset: 0x00000278
		public void setIntent(string intent)
		{
			this.m_intent = intent;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002084 File Offset: 0x00000284
		public Dictionary<string, object> toJson()
		{
			return new Dictionary<string, object>
			{
				{
					"action_type",
					this.m_actionType
				},
				{
					"activity",
					this.m_activity
				},
				{
					"intent",
					this.m_intent
				},
				{
					"browser",
					new Dictionary<string, object>
					{
						{
							"url",
							this.m_url
						},
						{
							"confirm",
							this.m_confirmUrl
						}
					}
				}
			};
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002114 File Offset: 0x00000314
		public bool isValid()
		{
			bool flag = this.m_actionType < ClickAction.TYPE_ACTIVITY || this.m_actionType > ClickAction.TYPE_INTENT;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = this.m_actionType == ClickAction.TYPE_URL;
				if (flag2)
				{
					bool flag3 = this.m_url.Length == 0 || this.m_confirmUrl < 0 || this.m_confirmUrl > 1;
					result = !flag3;
				}
				else
				{
					bool flag4 = this.m_actionType == ClickAction.TYPE_INTENT;
					if (flag4)
					{
						bool flag5 = this.m_intent.Length == 0;
						result = !flag5;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021BC File Offset: 0x000003BC
		public ClickAction()
		{
			this.m_actionType = 1;
			this.m_activity = "";
			this.m_url = "";
			this.m_intent = "";
		}

		// Token: 0x04000001 RID: 1
		public static int TYPE_ACTIVITY = 1;

		// Token: 0x04000002 RID: 2
		public static int TYPE_URL = 2;

		// Token: 0x04000003 RID: 3
		public static int TYPE_INTENT = 3;

		// Token: 0x04000004 RID: 4
		private int m_actionType;

		// Token: 0x04000005 RID: 5
		private string m_url;

		// Token: 0x04000006 RID: 6
		private int m_confirmUrl;

		// Token: 0x04000007 RID: 7
		private string m_activity;

		// Token: 0x04000008 RID: 8
		private string m_intent;
	}
}
