using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200004E RID: 78
	public static class SmsManager
	{
		// Token: 0x06000341 RID: 833 RVA: 0x0003F460 File Offset: 0x0003D660
		private static void SetPrepareCache(string userId, DataTable data)
		{
			string cacheKey = userId + "sms_prepare_send";
			DataCache.SetCache(cacheKey, data);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0003F484 File Offset: 0x0003D684
		private static DataTable PrepareTable()
		{
			return new DataTable
			{
				Columns = 
				{
					{
						"Num",
						typeof(int)
					},
					"ColumnId",
					"ColumnPath",
					"Module",
					"SendContent",
					"SendUserId",
					"SendUserName",
					"ReceiveUserId",
					"ReceiverName",
					"Phone",
					"IsGroupSend",
					"Description"
				}
			};
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0003F574 File Offset: 0x0003D774
		public static bool SendMessage(DataTable sendList)
		{
			bool flag = false;
			if (sendList != null && sendList.Rows.Count > 0)
			{
				int num = int.Parse(sendList.Rows[0]["ColumnId"].ToString());
				string columnPath = sendList.Rows[0]["ColumnPath"].ToString();
				if (SmsManager.IsSmsEnable(num, columnPath))
				{
					string md = SmsManager.GetMD5(SmsManager._sn + SmsManager._pwd);
					string g = sendList.Rows[0]["SendUserId"].ToString();
					string sendUserName = sendList.Rows[0]["SendUserName"].ToString();
					bool flag2 = bool.Parse(sendList.Rows[0]["IsGroupSend"].ToString());
					string description = sendList.Rows[0]["Description"].ToString();
					CodeTable.PaymentModule paymentModule = (CodeTable.PaymentModule)Enum.Parse(typeof(CodeTable.PaymentModule), sendList.Rows[0]["Module"].ToString());
					ECB.API.BLL.SMS_Records sms_Records = new ECB.API.BLL.SMS_Records();
					ECB.API.Model.SMS_Records sms_Records2 = new ECB.API.Model.SMS_Records();
					ECB.API.BLL.SMS_Records_Detail sms_Records_Detail = new ECB.API.BLL.SMS_Records_Detail();
					sms_Records2.ColumnId = new int?(num);
					sms_Records2.ColumnPath = columnPath;
					sms_Records2.Description = description;
					sms_Records2.SendTime = new DateTime?(DateTime.Now);
					sms_Records2.SendUserId = new Guid(g);
					sms_Records2.SendUserName = sendUserName;
					ECB.API.Model.SMS_Records sms_Records3 = sms_Records2;
					int num2 = (int)paymentModule;
					sms_Records3.Module = num2.ToString();
					if (flag2)
					{
						string text = sendList.Rows[0]["SendContent"].ToString();
						text = SmsManager._sign + text;
						List<string> list = new List<string>();
						foreach (object obj in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["Phone"].ToString());
						}
						if (list.Count > 0)
						{
							string mobiles = string.Join(",", list);
							flag = SmsApi.SendMessage(SmsManager._sn, md, mobiles, text, "", "", "");
							if (list.Count > 1)
							{
								sms_Records2.IsGroupSend = true;
							}
							else
							{
								sms_Records2.IsGroupSend = false;
							}
							if (flag)
							{
								sms_Records2.SendStatus = new int?(1);
								sms_Records2.SuccessCount = new int?(list.Count);
							}
							else
							{
								sms_Records2.SendStatus = new int?(2);
								sms_Records2.FailCount = new int?(list.Count);
							}
							Guid guid = Guid.NewGuid();
							sms_Records2.Id = guid;
							sms_Records.Add(sms_Records2);
							foreach (object obj2 in sendList.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								string g2 = dataRow["ReceiveUserId"].ToString();
								string name = dataRow["ReceiverName"].ToString();
								string text2 = dataRow["Phone"].ToString();
								sms_Records_Detail.Add(new ECB.API.Model.SMS_Records_Detail
								{
									ColumnId = new int?(num),
									ColumnPath = columnPath,
									Name = name,
									Phone = text2,
									RecordId = guid,
									SendContent = text,
									SendStatus = sms_Records2.SendStatus,
									UserId = new Guid(g2)
								});
							}
						}
					}
					else
					{
						Guid guid = Guid.NewGuid();
						sms_Records2.Id = guid;
						sms_Records.Add(sms_Records2);
						int num3 = 0;
						int num4 = 0;
						foreach (object obj3 in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							string g2 = dataRow["ReceiveUserId"].ToString();
							string name = dataRow["ReceiverName"].ToString();
							string text2 = dataRow["Phone"].ToString();
							string text = dataRow["SendContent"].ToString();
							text = SmsManager._sign + text;
							flag = SmsApi.SendMessage(SmsManager._sn, md, text2, text, "", "", "");
							ECB.API.Model.SMS_Records_Detail sms_Records_Detail2 = new ECB.API.Model.SMS_Records_Detail();
							if (flag)
							{
								num3++;
								sms_Records_Detail2.SendStatus = new int?(1);
							}
							else
							{
								num4++;
								sms_Records_Detail2.SendStatus = new int?(2);
							}
							sms_Records_Detail2.ColumnId = new int?(num);
							sms_Records_Detail2.ColumnPath = columnPath;
							sms_Records_Detail2.Name = name;
							sms_Records_Detail2.Phone = text2;
							sms_Records_Detail2.RecordId = guid;
							sms_Records_Detail2.SendContent = text;
							sms_Records_Detail2.UserId = new Guid(g2);
							sms_Records_Detail.Add(sms_Records_Detail2);
						}
						if (sendList.Rows.Count > 1)
						{
							sms_Records2.IsGroupSend = true;
						}
						else
						{
							sms_Records2.IsGroupSend = false;
						}
						if (num4 == sendList.Rows.Count)
						{
							sms_Records2.SendStatus = new int?(2);
						}
						else
						{
							sms_Records2.SendStatus = new int?(1);
						}
						sms_Records2.SuccessCount = new int?(num3);
						sms_Records2.FailCount = new int?(num4);
						sms_Records.Update(sms_Records2);
					}
				}
			}
			return flag;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0003FC1C File Offset: 0x0003DE1C
		public static bool SendMessageNoValidate(ECB.API.Model.BM_Areas modelArea, DataTable sendList)
		{
			bool flag = false;
			if (sendList != null && sendList.Rows.Count > 0)
			{
				int num = int.Parse(sendList.Rows[0]["ColumnId"].ToString());
				string columnPath = sendList.Rows[0]["ColumnPath"].ToString();
				if (SmsManager.IsSmsEnable(num, columnPath))
				{
					string md = SmsManager.GetMD5(SmsManager._sn + SmsManager._pwd);
					string g = sendList.Rows[0]["SendUserId"].ToString();
					string text = sendList.Rows[0]["SendUserName"].ToString();
					bool flag2 = bool.Parse(sendList.Rows[0]["IsGroupSend"].ToString());
					string str = sendList.Rows[0]["Description"].ToString();
					CodeTable.PaymentModule paymentModule = (CodeTable.PaymentModule)Enum.Parse(typeof(CodeTable.PaymentModule), sendList.Rows[0]["Module"].ToString());
					ECB.API.BLL.SMS_Records sms_Records = new ECB.API.BLL.SMS_Records();
					ECB.API.Model.SMS_Records sms_Records2 = new ECB.API.Model.SMS_Records();
					ECB.API.BLL.SMS_Records_Detail sms_Records_Detail = new ECB.API.BLL.SMS_Records_Detail();
					sms_Records2.ColumnId = new int?(num);
					sms_Records2.ColumnPath = columnPath;
					sms_Records2.Description = text + "同学：" + str;
					sms_Records2.SendTime = new DateTime?(DateTime.Now);
					sms_Records2.SendUserId = new Guid(g);
					sms_Records2.SendUserName = text;
					ECB.API.Model.SMS_Records sms_Records3 = sms_Records2;
					int num2 = (int)paymentModule;
					sms_Records3.Module = num2.ToString();
					ECB.API.BLL.SMS_Config sms_Config = new ECB.API.BLL.SMS_Config();
					ECB.API.Model.SMS_Config model = sms_Config.GetModel(num, columnPath);
					if (model != null)
					{
						SmsManager._sign = model.SignName;
					}
					if (flag2)
					{
						string text2 = sendList.Rows[0]["SendContent"].ToString();
						text2 = SmsManager._sign + text2;
						List<string> list = new List<string>();
						foreach (object obj in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["Phone"].ToString());
						}
						if (list.Count > 0)
						{
							string mobiles = string.Join(",", list);
							flag = SmsApi.SendMessage(SmsManager._sn, md, mobiles, text2, "", "", "");
							if (list.Count > 1)
							{
								sms_Records2.IsGroupSend = true;
							}
							else
							{
								sms_Records2.IsGroupSend = false;
							}
							if (flag)
							{
								sms_Records2.SendStatus = new int?(1);
								sms_Records2.SuccessCount = new int?(list.Count);
							}
							else
							{
								sms_Records2.SendStatus = new int?(2);
								sms_Records2.FailCount = new int?(list.Count);
							}
							Guid guid = Guid.NewGuid();
							sms_Records2.Id = guid;
							sms_Records.Add(sms_Records2);
							foreach (object obj2 in sendList.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								string g2 = dataRow["ReceiveUserId"].ToString();
								string name = dataRow["ReceiverName"].ToString();
								string text3 = dataRow["Phone"].ToString();
								sms_Records_Detail.Add(new ECB.API.Model.SMS_Records_Detail
								{
									ColumnId = new int?(num),
									ColumnPath = columnPath,
									Name = name,
									Phone = text3,
									RecordId = guid,
									SendContent = text2,
									SendStatus = sms_Records2.SendStatus,
									UserId = new Guid(g2)
								});
							}
						}
					}
					else
					{
						Guid guid = Guid.NewGuid();
						sms_Records2.Id = guid;
						sms_Records.Add(sms_Records2);
						int num3 = 0;
						int num4 = 0;
						foreach (object obj3 in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							string g2 = dataRow["ReceiveUserId"].ToString();
							string name = dataRow["ReceiverName"].ToString();
							string text3 = dataRow["Phone"].ToString();
							string text2 = dataRow["SendContent"].ToString();
							text2 = SmsManager._sign + text2;
							flag = SmsApi.SendMessage(SmsManager._sn, md, text3, text2, "", "", "");
							ECB.API.Model.SMS_Records_Detail sms_Records_Detail2 = new ECB.API.Model.SMS_Records_Detail();
							if (flag)
							{
								num3++;
								sms_Records_Detail2.SendStatus = new int?(1);
							}
							else
							{
								num4++;
								sms_Records_Detail2.SendStatus = new int?(2);
							}
							sms_Records_Detail2.ColumnId = new int?(num);
							sms_Records_Detail2.ColumnPath = columnPath;
							sms_Records_Detail2.Name = name;
							sms_Records_Detail2.Phone = text3;
							sms_Records_Detail2.RecordId = guid;
							sms_Records_Detail2.SendContent = text2;
							sms_Records_Detail2.UserId = new Guid(g2);
							sms_Records_Detail.Add(sms_Records_Detail2);
						}
						if (sendList.Rows.Count > 1)
						{
							sms_Records2.IsGroupSend = true;
						}
						else
						{
							sms_Records2.IsGroupSend = false;
						}
						if (num4 == sendList.Rows.Count)
						{
							sms_Records2.SendStatus = new int?(2);
						}
						else
						{
							sms_Records2.SendStatus = new int?(1);
						}
						sms_Records2.SuccessCount = new int?(num3);
						sms_Records2.FailCount = new int?(num4);
						sms_Records.Update(sms_Records2);
					}
				}
			}
			return flag;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x000402FC File Offset: 0x0003E4FC
		public static bool SendNoValidate(CodeTable.PaymentModule module, string description, ECB.API.Model.BM_Areas area, string sendUserId, string receiveUserId, string receiverName, string phone, string content)
		{
			bool result = false;
			DataTable dataTable = SmsManager.PrepareTable();
			if (SmsManager.IsSmsEnable(area))
			{
				if (!string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(content))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Num"] = 1;
					dataRow["ColumnId"] = area.ColumnID;
					dataRow["ColumnPath"] = area.ColumnPath;
					dataRow["Module"] = (int)module;
					dataRow["SendContent"] = content;
					dataRow["SendUserId"] = sendUserId;
					dataRow["SendUserName"] = new ECB.API.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
					dataRow["ReceiveUserId"] = receiveUserId;
					dataRow["ReceiverName"] = receiverName;
					dataRow["Phone"] = phone;
					dataRow["IsGroupSend"] = false;
					dataRow["Description"] = description;
					dataTable.Rows.Add(dataRow);
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				result = SmsManager.SendMessage(dataTable);
			}
			return result;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00040458 File Offset: 0x0003E658
		public static string GetMD5(string source)
		{
			string result;
			try
			{
				MD5 md = new MD5CryptoServiceProvider();
				byte[] value = md.ComputeHash(Encoding.UTF8.GetBytes(source));
				string text = BitConverter.ToString(value).Replace("-", "");
				result = text;
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000404BC File Offset: 0x0003E6BC
		public static bool IsSmsEnable(ECB.API.Model.BM_Areas area)
		{
			ECB.API.BLL.SMS_Config sms_Config = new ECB.API.BLL.SMS_Config();
			bool result = false;
			DataSet list = sms_Config.GetList(0, "charindex(columnpath,'" + area.ColumnPath + "')>0", "columnId desc");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				DataRow[] array = list.Tables[0].Select("columnId=" + area.ColumnID.ToString());
				DataRow dataRow;
				if (array.Length > 0)
				{
					dataRow = array[0];
				}
				else
				{
					dataRow = list.Tables[0].Rows[0];
				}
				if (dataRow != null && (dataRow["IsEnable"].ToString() == "1" || (bool)dataRow["IsEnable"]))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000405E0 File Offset: 0x0003E7E0
		private static bool IsSmsEnable(int columnId, string columnPath)
		{
			ECB.API.BLL.SMS_Config sms_Config = new ECB.API.BLL.SMS_Config();
			bool result = false;
			ECB.API.Model.SMS_Config model = sms_Config.GetModel(columnId, columnPath);
			if (model != null && model.IsEnable)
			{
				result = true;
				SmsManager._sn = model.Account;
				SmsManager._pwd = DESEncrypt.Decrypt(model.Password, "t@oZh1#888~");
				SmsManager._sign = model.SignName;
			}
			return result;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0004064C File Offset: 0x0003E84C
		private static string GetErrorInfo(SmsManager.ErrorCode code)
		{
			string result = string.Empty;
			switch (code)
			{
			case SmsManager.ErrorCode.NotEnable:
				result = "当前用户所在地区未开启短信模块！";
				break;
			case SmsManager.ErrorCode.OutOfLimit:
				result = "当前用户已超出当天短信发送限制次数！";
				break;
			}
			return result;
		}

		// Token: 0x04000175 RID: 373
		private static string _sn = string.Empty;

		// Token: 0x04000176 RID: 374
		private static string _pwd = string.Empty;

		// Token: 0x04000177 RID: 375
		private static string _sign = string.Empty;

		// Token: 0x0200004F RID: 79
		private enum ErrorCode
		{
			// Token: 0x04000179 RID: 377
			NotEnable,
			// Token: 0x0400017A RID: 378
			OutOfLimit,
			// Token: 0x0400017B RID: 379
			Success
		}
	}
}
