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
	// Token: 0x020000B0 RID: 176
	public class zz_kq_inout : IHttpHandler
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x0006AC10 File Offset: 0x00068E10
		public void ProcessRequest(HttpContext context)
		{
			zz_kq_inout.Resault resault = new zz_kq_inout.Resault();
			ECB.PC.BLL.api_kq_inout api_kq_inout = new ECB.PC.BLL.api_kq_inout();
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			resault.code = false;
			int num = 0;
			string value = "";
			zz_kq_inout.log.Debug("inout api in");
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
				value = stringBuilder.ToString();
			}
			catch (Exception)
			{
			}
			bool flag = string.IsNullOrEmpty(value);
			if (flag)
			{
				resault.msg = "parameter error";
			}
			else
			{
				List<ECB.PC.Model.api_kq_inout> list = new List<ECB.PC.Model.api_kq_inout>();
				try
				{
					list = JsonConvert.DeserializeObject<List<ECB.PC.Model.api_kq_inout>>(value);
				}
				catch (Exception)
				{
					resault.msg = "parameter format error";
				}
				bool flag2 = list.Count > 0;
				if (flag2)
				{
					foreach (ECB.PC.Model.api_kq_inout api_kq_inout2 in list)
					{
						try
						{
							ECB.PC.Model.api_kq_inout api_kq_inout3 = new ECB.PC.Model.api_kq_inout();
							bool flag3 = !string.IsNullOrEmpty(api_kq_inout2.CardNo);
							if (flag3)
							{
								YunEdu.Model.aspnet_Membership modelByICCardNo = aspnet_Membership.GetModelByICCardNo(api_kq_inout2.CardNo);
								bool flag4 = modelByICCardNo != null;
								if (flag4)
								{
									api_kq_inout3.Name = modelByICCardNo.CName;
									api_kq_inout3.IdCardNo = modelByICCardNo.IDCardNo;
									api_kq_inout3.ColumnId = new int?(modelByICCardNo.ColumnID);
									api_kq_inout3.UserId = modelByICCardNo.UserId;
									api_kq_inout3.ColumnPath = modelByICCardNo.ColumnPath;
									zz_kq_inout.log.Debug("inout api :ColumnPath" + modelByICCardNo.ColumnPath);
								}
							}
							api_kq_inout3.Id = Guid.NewGuid();
							api_kq_inout3.CardNo = api_kq_inout2.CardNo;
							api_kq_inout3.AttendanceType = api_kq_inout2.AttendanceType;
							api_kq_inout3.DeviceNo = api_kq_inout2.DeviceNo;
							api_kq_inout3.Place = "";
							api_kq_inout3.ReadDateTime = api_kq_inout2.ReadDateTime;
							api_kq_inout3.SendDateTime = null;
							api_kq_inout3.PlaceType = null;
							api_kq_inout3.IsPush = new int?(0);
							api_kq_inout3.Company = "zz";
							bool flag5 = api_kq_inout.Add(api_kq_inout3);
							if (flag5)
							{
								num++;
							}
							else
							{
								resault.msg = "CardNo:" + api_kq_inout2.CardNo + " import faile";
							}
						}
						catch (Exception)
						{
						}
					}
					bool flag6 = num == list.Count;
					if (flag6)
					{
						resault.code = true;
						resault.msg = "success:" + num.ToString();
					}
					else
					{
						resault.msg = string.Concat(new string[]
						{
							"success:",
							num.ToString(),
							",faile:",
							(list.Count - num).ToString(),
							",info:",
							resault.msg
						});
					}
				}
			}
			zz_kq_inout.log.Debug("inout api:" + resault.msg);
			context.Response.Write(JsonConvert.SerializeObject(resault));
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0006B000 File Offset: 0x00069200
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400097C RID: 2428
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x020000D2 RID: 210
		public class Resault
		{
			// Token: 0x1700004E RID: 78
			// (get) Token: 0x0600062D RID: 1581 RVA: 0x00090450 File Offset: 0x0008E650
			// (set) Token: 0x0600062E RID: 1582 RVA: 0x00090458 File Offset: 0x0008E658
			public bool code { get; set; }

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x0600062F RID: 1583 RVA: 0x00090461 File Offset: 0x0008E661
			// (set) Token: 0x06000630 RID: 1584 RVA: 0x00090469 File Offset: 0x0008E669
			public string msg { get; set; }
		}
	}
}
