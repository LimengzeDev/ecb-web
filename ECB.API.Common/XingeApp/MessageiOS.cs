using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace XingeApp
{
	// Token: 0x02000004 RID: 4
	public class MessageiOS
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002838 File Offset: 0x00000A38
		public MessageiOS()
		{
			this.m_sendTime = "";
			this.m_acceptTimes = new List<TimeInterval>();
			this.m_raw = "";
			this.m_alertStr = "";
			this.m_badge = 0;
			this.m_sound = "";
			this.m_category = "";
			this.m_loopInterval = -1;
			this.m_loopTimes = -1;
			this.m_type = XGPushConstants.OrdinaryMessage;
			this.m_title = "";
			this.m_subtitle = "";
			this.m_pushID = 0;
			this.m_badgeType = -1;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000028D3 File Offset: 0x00000AD3
		public void setType(string type)
		{
			this.m_type = type;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000028E0 File Offset: 0x00000AE0
		public string getType()
		{
			return this.m_type;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000028F8 File Offset: 0x00000AF8
		public void setExpireTime(int expireTime)
		{
			this.m_expireTime = expireTime;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002904 File Offset: 0x00000B04
		public int getExpireTime()
		{
			return this.m_expireTime;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000291C File Offset: 0x00000B1C
		public void setSendTime(string sendTime)
		{
			this.m_sendTime = sendTime;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002928 File Offset: 0x00000B28
		public string getSendTime()
		{
			return this.m_sendTime;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002940 File Offset: 0x00000B40
		public void addAcceptTime(TimeInterval acceptTime)
		{
			this.m_acceptTimes.Add(acceptTime);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002950 File Offset: 0x00000B50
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

		// Token: 0x0600002D RID: 45 RVA: 0x000029C4 File Offset: 0x00000BC4
		public void setCustom(Dictionary<string, object> custom)
		{
			this.m_custom = custom;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000029CE File Offset: 0x00000BCE
		public void setRaw(string raw)
		{
			this.m_raw = raw;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000029D8 File Offset: 0x00000BD8
		public void setAlert(string alert)
		{
			this.m_alertStr = alert;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000029E2 File Offset: 0x00000BE2
		public void setAlert(Dictionary<string, object> alert)
		{
			this.m_alertJo = alert;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000029EC File Offset: 0x00000BEC
		[Obsolete("方法已经停用，请使用setBadgeType")]
		public void setBadge(int badge)
		{
			this.m_badge = badge;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000029F6 File Offset: 0x00000BF6
		public void setTitle(string title)
		{
			this.m_title = title;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002A00 File Offset: 0x00000C00
		public void setSubTitle(string title)
		{
			this.m_subtitle = title;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002A0A File Offset: 0x00000C0A
		public void setSound(string sound)
		{
			this.m_sound = sound;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002A14 File Offset: 0x00000C14
		public void setCategory(string category)
		{
			this.m_category = category;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A20 File Offset: 0x00000C20
		public int getLoopInterval()
		{
			return this.m_loopInterval;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002A38 File Offset: 0x00000C38
		public void setLoopInterval(int loopInterval)
		{
			this.m_loopInterval = loopInterval;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002A44 File Offset: 0x00000C44
		public int getLoopTimes()
		{
			return this.m_loopTimes;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002A5C File Offset: 0x00000C5C
		public void setLoopTimes(int loopTimes)
		{
			this.m_loopTimes = loopTimes;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002A66 File Offset: 0x00000C66
		public void setPushID(int pushid)
		{
			this.m_pushID = pushid;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002A70 File Offset: 0x00000C70
		public int getPushID()
		{
			return this.m_pushID;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002A88 File Offset: 0x00000C88
		public void setBadgeType(int type)
		{
			this.m_badgeType = type;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002A94 File Offset: 0x00000C94
		public int badgeType()
		{
			return this.m_badgeType;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002AAC File Offset: 0x00000CAC
		public bool isValid()
		{
			bool flag = this.m_raw.Length != 0;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = this.m_expireTime < 0 || this.m_expireTime > 259200;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = this.m_type != XGPushConstants.OrdinaryMessage && this.m_type != XGPushConstants.SilentMessage && this.m_type != "0";
					if (flag3)
					{
						result = false;
					}
					else
					{
						foreach (TimeInterval timeInterval in this.m_acceptTimes)
						{
							bool flag4 = !timeInterval.isValid();
							if (flag4)
							{
								return false;
							}
						}
						bool flag5 = this.m_loopInterval > 0 && this.m_loopTimes > 0 && (this.m_loopTimes - 1) * this.m_loopInterval + 1 > 15;
						result = !flag5;
					}
				}
			}
			return result;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002BCC File Offset: 0x00000DCC
		public object toJson()
		{
			bool flag = this.m_raw.Length != 0;
			object result;
			if (flag)
			{
				result = this.m_raw;
			}
			else
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("accept_time", this.acceptTimeToJsonArray());
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
				bool flag2 = this.m_type.Equals(XGPushConstants.OrdinaryMessage) || this.m_type == "0";
				if (flag2)
				{
					Dictionary<string, object> value = new Dictionary<string, object>();
					dictionary2.Add("alert", value);
					dictionary2.Add("badge_type", this.m_badgeType);
					bool flag3 = this.m_sound.Length != 0;
					if (flag3)
					{
						dictionary2.Add("sound", this.m_sound);
					}
					bool flag4 = this.m_category.Length != 0;
					if (flag4)
					{
						dictionary2.Add("category", this.m_category);
					}
					bool flag5 = this.m_subtitle.Length != 0;
					if (flag5)
					{
						dictionary3.Add("subtitle", this.m_subtitle);
					}
					bool flag6 = this.m_title.Length != 0;
					if (flag6)
					{
						dictionary.Add("title", this.m_title);
					}
					bool flag7 = this.m_alertStr.Length != 0;
					if (flag7)
					{
						dictionary.Add("content", this.m_alertStr);
					}
				}
				else
				{
					bool flag8 = this.m_type.Equals(XGPushConstants.SilentMessage);
					if (flag8)
					{
						dictionary2.Add("content-available", 1);
					}
				}
				dictionary3.Add("aps", dictionary2);
				bool flag9 = this.m_custom != null;
				if (flag9)
				{
					foreach (KeyValuePair<string, object> keyValuePair in this.m_custom)
					{
						dictionary3.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				dictionary.Add("ios", dictionary3);
				result = dictionary;
			}
			return result;
		}

		// Token: 0x04000017 RID: 23
		private int m_expireTime;

		// Token: 0x04000018 RID: 24
		private string m_sendTime;

		// Token: 0x04000019 RID: 25
		private List<TimeInterval> m_acceptTimes;

		// Token: 0x0400001A RID: 26
		private string m_type;

		// Token: 0x0400001B RID: 27
		private Dictionary<string, object> m_custom;

		// Token: 0x0400001C RID: 28
		private string m_raw;

		// Token: 0x0400001D RID: 29
		private string m_alertStr;

		// Token: 0x0400001E RID: 30
		private Dictionary<string, object> m_alertJo;

		// Token: 0x0400001F RID: 31
		private int m_badge;

		// Token: 0x04000020 RID: 32
		private string m_sound;

		// Token: 0x04000021 RID: 33
		private string m_category;

		// Token: 0x04000022 RID: 34
		private int m_loopInterval;

		// Token: 0x04000023 RID: 35
		private int m_loopTimes;

		// Token: 0x04000024 RID: 36
		private string m_title;

		// Token: 0x04000025 RID: 37
		private string m_subtitle;

		// Token: 0x04000026 RID: 38
		private int m_pushID;

		// Token: 0x04000027 RID: 39
		private int m_badgeType;
	}
}
