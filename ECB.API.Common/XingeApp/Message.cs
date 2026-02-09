using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace XingeApp
{
	// Token: 0x02000003 RID: 3
	public class Message
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002204 File Offset: 0x00000404
		public Message()
		{
			this.m_title = "";
			this.m_content = "";
			this.m_sendTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			this.m_acceptTimes = new List<TimeInterval>();
			this.m_multiPkg = 0;
			this.m_raw = "";
			this.m_loopInterval = -1;
			this.m_loopTimes = -1;
			this.m_action = new ClickAction();
			this.m_style = new Style(0);
			this.m_pushID = 0;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002290 File Offset: 0x00000490
		public void setTitle(string title)
		{
			this.m_title = title;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000229A File Offset: 0x0000049A
		public void setContent(string content)
		{
			this.m_content = content;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022A4 File Offset: 0x000004A4
		public void setExpireTime(int expireTime)
		{
			this.m_expireTime = expireTime;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022B0 File Offset: 0x000004B0
		public int getExpireTime()
		{
			return this.m_expireTime;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022C8 File Offset: 0x000004C8
		public void setSendTime(string sendTime)
		{
			this.m_sendTime = sendTime;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000022D4 File Offset: 0x000004D4
		public string getSendTime()
		{
			return this.m_sendTime;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022EC File Offset: 0x000004EC
		public void addAcceptTime(TimeInterval acceptTime)
		{
			this.m_acceptTimes.Add(acceptTime);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000022FC File Offset: 0x000004FC
		public JArray acceptTimeToJsonArray()
		{
			JArray jarray = new JArray();
			foreach (TimeInterval timeInterval in this.m_acceptTimes)
			{
				JObject item = JObject.FromObject(timeInterval.toJson());
				jarray.Add(item);
			}
			return jarray;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002370 File Offset: 0x00000570
		public void setType(string type)
		{
			this.m_type = type;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000237C File Offset: 0x0000057C
		public string getType()
		{
			return this.m_type;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002394 File Offset: 0x00000594
		public void setMultiPkg(int multiPkg)
		{
			this.m_multiPkg = multiPkg;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023A0 File Offset: 0x000005A0
		public int getMultiPkg()
		{
			return this.m_multiPkg;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023B8 File Offset: 0x000005B8
		public void setStyle(Style style)
		{
			this.m_style = style;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000023C2 File Offset: 0x000005C2
		public void setAction(ClickAction action)
		{
			this.m_action = action;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000023CC File Offset: 0x000005CC
		public void setCustom(Dictionary<string, object> custom)
		{
			this.m_custom = custom;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000023D6 File Offset: 0x000005D6
		public void setRaw(string raw)
		{
			this.m_raw = raw;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023E0 File Offset: 0x000005E0
		public string getRaw()
		{
			return this.m_raw;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000023F8 File Offset: 0x000005F8
		public int getLoopInterval()
		{
			return this.m_loopInterval;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002410 File Offset: 0x00000610
		public void setLoopInterval(int loopInterval)
		{
			this.m_loopInterval = loopInterval;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000241C File Offset: 0x0000061C
		public int getLoopTimes()
		{
			return this.m_loopTimes;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002434 File Offset: 0x00000634
		public void setLoopTimes(int loopTimes)
		{
			this.m_loopTimes = loopTimes;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000243E File Offset: 0x0000063E
		public void setPushID(int pushid)
		{
			this.m_pushID = pushid;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002448 File Offset: 0x00000648
		public int getPushID()
		{
			return this.m_pushID;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002460 File Offset: 0x00000660
		public bool isValid()
		{
			bool flag = this.m_type != XGPushConstants.OrdinaryMessage && this.m_type != XGPushConstants.SilentMessage && this.m_type != "1" && this.m_type != "2";
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = this.m_multiPkg < 0 || this.m_multiPkg > 1;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = this.m_type == XGPushConstants.OrdinaryMessage || this.m_type != "1";
					if (flag3)
					{
						bool flag4 = !this.m_style.isValid();
						if (flag4)
						{
							return false;
						}
						bool flag5 = !this.m_action.isValid();
						if (flag5)
						{
							return false;
						}
					}
					bool flag6 = this.m_expireTime < 0 || this.m_expireTime > 259200;
					if (flag6)
					{
						result = false;
					}
					else
					{
						foreach (TimeInterval timeInterval in this.m_acceptTimes)
						{
							bool flag7 = !timeInterval.isValid();
							if (flag7)
							{
								return false;
							}
						}
						bool flag8 = this.m_loopInterval > 0 && this.m_loopTimes > 0 && (this.m_loopTimes - 1) * this.m_loopInterval + 1 > 15;
						result = !flag8;
					}
				}
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000025FC File Offset: 0x000007FC
		public object toJson()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary.Add("title", this.m_title);
			dictionary.Add("content", this.m_content);
			dictionary.Add("accept_time", this.acceptTimeToJsonArray());
			bool flag = this.m_type.Equals(XGPushConstants.OrdinaryMessage);
			if (flag)
			{
				dictionary2.Add("builder_id", this.m_style.getBuilderId());
				dictionary2.Add("ring", this.m_style.getRing());
				dictionary2.Add("vibrate", this.m_style.getVibrate());
				dictionary2.Add("clearable", this.m_style.getClearable());
				dictionary2.Add("n_id", this.m_style.getNId());
				dictionary2.Add("ring_raw", this.m_style.getRingRaw());
				dictionary2.Add("lights", this.m_style.getLights());
				dictionary2.Add("icon_type", this.m_style.getIconType());
				dictionary2.Add("icon_res", this.m_style.getIconRes());
				dictionary2.Add("style_id", this.m_style.getStyleId());
				dictionary2.Add("small_icon", this.m_style.getSmallIcon());
				dictionary2.Add("action", this.m_action.toJson());
			}
			else
			{
				bool flag2 = this.m_type.Equals(XGPushConstants.SilentMessage);
				if (flag2)
				{
				}
			}
			bool flag3 = this.m_custom != null;
			if (flag3)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.m_custom)
				{
					dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			dictionary.Add("android", dictionary2);
			return dictionary;
		}

		// Token: 0x04000009 RID: 9
		private string m_title;

		// Token: 0x0400000A RID: 10
		private string m_content;

		// Token: 0x0400000B RID: 11
		private int m_expireTime;

		// Token: 0x0400000C RID: 12
		private string m_sendTime;

		// Token: 0x0400000D RID: 13
		private List<TimeInterval> m_acceptTimes;

		// Token: 0x0400000E RID: 14
		private string m_type;

		// Token: 0x0400000F RID: 15
		private int m_multiPkg;

		// Token: 0x04000010 RID: 16
		private Style m_style;

		// Token: 0x04000011 RID: 17
		private ClickAction m_action;

		// Token: 0x04000012 RID: 18
		private Dictionary<string, object> m_custom;

		// Token: 0x04000013 RID: 19
		private string m_raw;

		// Token: 0x04000014 RID: 20
		private int m_loopInterval;

		// Token: 0x04000015 RID: 21
		private int m_loopTimes;

		// Token: 0x04000016 RID: 22
		private int m_pushID;
	}
}
