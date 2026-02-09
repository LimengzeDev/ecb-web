using System;
using System.Collections.Generic;

namespace XingeApp
{
	// Token: 0x02000007 RID: 7
	public class TimeInterval
	{
		// Token: 0x06000052 RID: 82 RVA: 0x000030D2 File Offset: 0x000012D2
		public TimeInterval(int startHour, int startMin, int endHour, int endMin)
		{
			this.m_startHour = startHour;
			this.m_startMin = startMin;
			this.m_endHour = endHour;
			this.m_endMin = endMin;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000030FC File Offset: 0x000012FC
		public bool isValid()
		{
			return this.m_startHour >= 0 && this.m_startHour <= 23 && this.m_startMin >= 0 && this.m_startMin <= 59 && this.m_endHour >= 0 && this.m_endHour <= 23 && this.m_endMin >= 0 && this.m_endMin <= 59;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000316C File Offset: 0x0000136C
		public Dictionary<string, object> toJson()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary2.Add("hour", this.m_startHour.ToString());
			dictionary2.Add("min", this.m_startMin.ToString());
			dictionary3.Add("hour", this.m_endHour.ToString());
			dictionary3.Add("min", this.m_endMin.ToString());
			dictionary.Add("start", dictionary2);
			dictionary.Add("end", dictionary3);
			return dictionary;
		}

		// Token: 0x04000035 RID: 53
		private int m_startHour;

		// Token: 0x04000036 RID: 54
		private int m_startMin;

		// Token: 0x04000037 RID: 55
		private int m_endHour;

		// Token: 0x04000038 RID: 56
		private int m_endMin;
	}
}
