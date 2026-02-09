using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using log4net;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.api
{
	// Token: 0x020000AF RID: 175
	public class tb_kq_inout : IHttpHandler
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x0006A714 File Offset: 0x00068914
		public void ProcessRequest(HttpContext context)
		{
			tb_kq_inout.Resault resault = new tb_kq_inout.Resault();
			ECB.PC.BLL.api_kq_inout api_kq_inout = new ECB.PC.BLL.api_kq_inout();
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos();
			ECB.PC.BLL.ecb_iccard_bind ecb_iccard_bind = new ECB.PC.BLL.ecb_iccard_bind();
			resault.code = "111111";
			int num = 0;
			string text = "";
			tb_kq_inout.log.Debug("inout api in");
			try
			{
				Stream inputStream = context.Request.InputStream;
				byte[] array = new byte[inputStream.Length];
				StringBuilder stringBuilder = new StringBuilder();
				int count;
				while ((count = inputStream.Read(array, 0, (int)inputStream.Length)) > 0)
				{
					stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
				}
				inputStream.Flush();
				inputStream.Close();
				inputStream.Dispose();
				text = stringBuilder.ToString();
			}
			catch (Exception)
			{
			}
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				resault.msg = "parameter error empty";
			}
			else
			{
				tb_kq_inout.tbData tbData = new tb_kq_inout.tbData();
				try
				{
					tbData = JsonConvert.DeserializeObject<tb_kq_inout.tbData>(text);
				}
				catch (Exception)
				{
					resault.msg = "parameter format error:" + text;
				}
				bool flag2 = tbData.reportDataList != null && tbData.reportDataList.Count > 0;
				if (flag2)
				{
					foreach (tb_kq_inout.reportData reportData in tbData.reportDataList)
					{
						try
						{
							ECB.PC.Model.api_kq_inout api_kq_inout2 = new ECB.PC.Model.api_kq_inout();
							bool flag3 = !string.IsNullOrEmpty(reportData.cardId);
							if (flag3)
							{
								ECB.PC.Model.ecb_iccard_bind model = ecb_iccard_bind.GetModel(reportData.cardId);
								bool flag4 = model != null;
								if (flag4)
								{
									YunEdu.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(model.UserId);
									bool flag5 = model2 != null;
									if (flag5)
									{
										api_kq_inout2.Name = model2.CName;
										api_kq_inout2.IdCardNo = model2.IDCardNo;
										api_kq_inout2.ColumnId = new int?(model2.ColumnID);
										api_kq_inout2.UserId = model2.UserId;
										api_kq_inout2.ColumnPath = model2.ColumnPath;
									}
									ECB.PC.Model.JC_ClassInfos classByStudentId = jc_ClassInfos.GetClassByStudentId(model2.UserId);
									bool flag6 = classByStudentId != null;
									if (flag6)
									{
										int attendStage = 0;
										api_kq_inout2.ClassId = classByStudentId.ID;
										api_kq_inout2.ClassName = classByStudentId.ClassName;
										api_kq_inout2.GradeId = classByStudentId.GradeId;
										api_kq_inout2.TeacherNo = classByStudentId.TeacherNo;
										api_kq_inout2.AttendanceStatus = api_kq_inout.GetAttendanceStatus(classByStudentId.GradeId, reportData.scanTime, reportData.type, out attendStage);
										api_kq_inout2.AttendStage = attendStage;
									}
								}
							}
							api_kq_inout2.Id = Guid.NewGuid();
							api_kq_inout2.CardNo = reportData.cardId;
							api_kq_inout2.AttendanceType = reportData.type;
							api_kq_inout2.DeviceNo = reportData.equipmentId;
							api_kq_inout2.Place = "";
							api_kq_inout2.ReadDateTime = new DateTime?(reportData.scanTime);
							api_kq_inout2.SendDateTime = null;
							api_kq_inout2.PlaceType = null;
							api_kq_inout2.IsPush = new int?(0);
							api_kq_inout2.Company = "tb";
							bool flag7 = api_kq_inout.Add(api_kq_inout2);
							if (flag7)
							{
								num++;
							}
							else
							{
								resault.msg = "CardNo:" + reportData.cardId + " import faile";
							}
						}
						catch (Exception ex)
						{
							resault.msg = ex.ToString();
						}
					}
					bool flag8 = num == tbData.reportDataList.Count;
					if (flag8)
					{
						resault.code = "000000";
						resault.msg = "success:" + num.ToString();
					}
					else
					{
						resault.msg = string.Concat(new string[]
						{
							"success:",
							num.ToString(),
							",faile:",
							(tbData.reportDataList.Count - num).ToString(),
							",info:",
							resault.msg
						});
					}
				}
			}
			tb_kq_inout.log.Debug("inout api:" + resault.msg);
			context.Response.Write(JsonConvert.SerializeObject(resault));
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0006ABE4 File Offset: 0x00068DE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400097B RID: 2427
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x020000CF RID: 207
		public class tbData
		{
			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600061A RID: 1562 RVA: 0x000903C8 File Offset: 0x0008E5C8
			// (set) Token: 0x0600061B RID: 1563 RVA: 0x000903D0 File Offset: 0x0008E5D0
			public string company { get; set; }

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600061C RID: 1564 RVA: 0x000903D9 File Offset: 0x0008E5D9
			// (set) Token: 0x0600061D RID: 1565 RVA: 0x000903E1 File Offset: 0x0008E5E1
			public List<tb_kq_inout.reportData> reportDataList { get; set; }
		}

		// Token: 0x020000D0 RID: 208
		public class reportData
		{
			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600061F RID: 1567 RVA: 0x000903EA File Offset: 0x0008E5EA
			// (set) Token: 0x06000620 RID: 1568 RVA: 0x000903F2 File Offset: 0x0008E5F2
			public string cardId { get; set; }

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000621 RID: 1569 RVA: 0x000903FB File Offset: 0x0008E5FB
			// (set) Token: 0x06000622 RID: 1570 RVA: 0x00090403 File Offset: 0x0008E603
			public string equipmentId { get; set; }

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000623 RID: 1571 RVA: 0x0009040C File Offset: 0x0008E60C
			// (set) Token: 0x06000624 RID: 1572 RVA: 0x00090414 File Offset: 0x0008E614
			public string type { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x06000625 RID: 1573 RVA: 0x0009041D File Offset: 0x0008E61D
			// (set) Token: 0x06000626 RID: 1574 RVA: 0x00090425 File Offset: 0x0008E625
			public DateTime scanTime { get; set; }
		}

		// Token: 0x020000D1 RID: 209
		public class Resault
		{
			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000628 RID: 1576 RVA: 0x0009042E File Offset: 0x0008E62E
			// (set) Token: 0x06000629 RID: 1577 RVA: 0x00090436 File Offset: 0x0008E636
			public string code { get; set; }

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x0600062A RID: 1578 RVA: 0x0009043F File Offset: 0x0008E63F
			// (set) Token: 0x0600062B RID: 1579 RVA: 0x00090447 File Offset: 0x0008E647
			public string msg { get; set; }
		}
	}
}
