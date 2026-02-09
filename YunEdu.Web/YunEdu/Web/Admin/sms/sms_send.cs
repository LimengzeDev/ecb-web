using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000095 RID: 149
	public static class sms_send
	{
		// Token: 0x06000390 RID: 912 RVA: 0x0003EE64 File Offset: 0x0003D064
		private static void SetPrepareCache(string userId, DataTable data)
		{
			string cacheKey = userId + "sms_prepare_send";
			DataCache.SetCache(cacheKey, data);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0003EE84 File Offset: 0x0003D084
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

		// Token: 0x06000392 RID: 914 RVA: 0x0003EF70 File Offset: 0x0003D170
		public static string PrepareSend(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, string receiveUserId, string receiverName, string phone, string content)
		{
			DataTable dataTable = sms_send.PrepareTable();
			sms_send.ErrorCode code = sms_send.ErrorCode.Success;
			if (sms_send.IsSmsEnable(area))
			{
				if (sms_send.IsExceedLimited(area.ColumnID, sendUserId, 1))
				{
					if (!string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(content) && sms_send.ValidateUserRight(module, area.ColumnID.ToString(), receiveUserId, phone, content))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Num"] = 1;
						dataRow["ColumnId"] = area.ColumnID;
						dataRow["ColumnPath"] = area.ColumnPath;
						dataRow["Module"] = (int)module;
						dataRow["SendContent"] = content;
						dataRow["SendUserId"] = sendUserId;
						dataRow["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
						dataRow["ReceiveUserId"] = receiveUserId;
						dataRow["ReceiverName"] = receiverName;
						dataRow["Phone"] = phone;
						dataRow["IsGroupSend"] = false;
						dataRow["Description"] = description;
						dataTable.Rows.Add(dataRow);
					}
				}
				else
				{
					code = sms_send.ErrorCode.OutOfLimit;
					dataTable.Rows.Clear();
				}
			}
			else
			{
				code = sms_send.ErrorCode.NotEnable;
			}
			string errorInfo = sms_send.GetErrorInfo(code);
			sms_send.SetPrepareCache(sendUserId, dataTable);
			return errorInfo;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0003F0D0 File Offset: 0x0003D2D0
		public static string PrepareSendNoValidate(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, string receiveUserId, string receiverName, string phone, string content)
		{
			DataTable dataTable = sms_send.PrepareTable();
			sms_send.ErrorCode code = sms_send.ErrorCode.Success;
			if (sms_send.IsSmsEnable(area))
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
					dataRow["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
					dataRow["ReceiveUserId"] = receiveUserId;
					dataRow["ReceiverName"] = receiverName;
					dataRow["Phone"] = phone;
					dataRow["IsGroupSend"] = false;
					dataRow["Description"] = description;
					dataTable.Rows.Add(dataRow);
				}
			}
			else
			{
				code = sms_send.ErrorCode.NotEnable;
			}
			string errorInfo = sms_send.GetErrorInfo(code);
			sms_send.SetPrepareCache(sendUserId, dataTable);
			return errorInfo;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0003F1F0 File Offset: 0x0003D3F0
		public static string PrepareSend(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, DataTable receiveUsers, string content, bool isEncript = false)
		{
			DataTable dataTable = sms_send.PrepareTable();
			sms_send.ErrorCode code = sms_send.ErrorCode.Success;
			if (sms_send.IsSmsEnable(area))
			{
				if (receiveUsers != null && receiveUsers.Rows.Count > 0 && !string.IsNullOrEmpty(content))
				{
					int num = 1;
					foreach (object obj in receiveUsers.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["UserId"].ToString();
						string value = dataRow["Name"].ToString();
						if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
						{
							string text2 = dataRow["Phone"].ToString();
							if (isEncript)
							{
								text2 = DESEncrypt.Decrypt(text2);
								if (string.IsNullOrEmpty(text2))
								{
									continue;
								}
							}
							else
							{
								try
								{
									if (!PageValidate.IsMobilePhone(text2))
									{
										text2 = DESEncrypt.Decrypt(text2);
									}
								}
								catch (Exception)
								{
									continue;
								}
								if (string.IsNullOrEmpty(text2))
								{
									continue;
								}
							}
							if (sms_send.ValidateUserRight(module, area.ColumnID.ToString(), text, text2, content))
							{
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2["Num"] = num;
								dataRow2["ColumnId"] = area.ColumnID;
								dataRow2["ColumnPath"] = area.ColumnPath;
								dataRow2["Module"] = (int)module;
								dataRow2["SendContent"] = content;
								dataRow2["SendUserId"] = sendUserId;
								dataRow2["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
								dataRow2["ReceiveUserId"] = text;
								dataRow2["ReceiverName"] = value;
								dataRow2["Phone"] = text2;
								dataRow2["IsGroupSend"] = true;
								dataRow2["Description"] = description;
								dataTable.Rows.Add(dataRow2);
								num++;
							}
						}
					}
				}
				if (!sms_send.IsExceedLimited(area.ColumnID, sendUserId, dataTable.Rows.Count))
				{
					code = sms_send.ErrorCode.OutOfLimit;
					dataTable.Rows.Clear();
				}
			}
			else
			{
				code = sms_send.ErrorCode.NotEnable;
			}
			string errorInfo = sms_send.GetErrorInfo(code);
			sms_send.SetPrepareCache(sendUserId, dataTable);
			return errorInfo;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0003F490 File Offset: 0x0003D690
		public static string PrepareSend(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, DataTable sendInfos, bool isEncript = false, bool isUserNull = false)
		{
			DataTable dataTable = sms_send.PrepareTable();
			sms_send.ErrorCode code = sms_send.ErrorCode.Success;
			if (sms_send.IsSmsEnable(area))
			{
				if (sendInfos != null && sendInfos.Rows.Count > 0)
				{
					int num = 1;
					foreach (object obj in sendInfos.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["Content"].ToString();
						if (!string.IsNullOrEmpty(text))
						{
							string text2 = dataRow["UserId"].ToString();
							string value = dataRow["Name"].ToString();
							if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
							{
								string text3 = dataRow["Phone"].ToString();
								if (isEncript)
								{
									text3 = DESEncrypt.Decrypt(text3);
									if (string.IsNullOrEmpty(text3))
									{
										continue;
									}
								}
								else
								{
									try
									{
										if (!PageValidate.IsMobilePhone(text3))
										{
											text3 = DESEncrypt.Decrypt(text3);
										}
									}
									catch (Exception)
									{
										continue;
									}
									if (string.IsNullOrEmpty(text3))
									{
										continue;
									}
								}
								if (sms_send.ValidateUserRight(module, area.ColumnID.ToString(), text2, text3, text) || isUserNull)
								{
									DataRow dataRow2 = dataTable.NewRow();
									dataRow2["Num"] = num;
									dataRow2["ColumnId"] = area.ColumnID;
									dataRow2["ColumnPath"] = area.ColumnPath;
									dataRow2["Module"] = (int)module;
									dataRow2["SendContent"] = text;
									dataRow2["SendUserId"] = sendUserId;
									dataRow2["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
									dataRow2["ReceiveUserId"] = text2;
									dataRow2["ReceiverName"] = value;
									dataRow2["Phone"] = text3;
									dataRow2["IsGroupSend"] = false;
									dataRow2["Description"] = description;
									dataTable.Rows.Add(dataRow2);
									num++;
								}
							}
						}
					}
				}
				if (!sms_send.IsExceedLimited(area.ColumnID, sendUserId, dataTable.Rows.Count))
				{
					code = sms_send.ErrorCode.OutOfLimit;
					dataTable.Rows.Clear();
				}
			}
			else
			{
				code = sms_send.ErrorCode.NotEnable;
			}
			string errorInfo = sms_send.GetErrorInfo(code);
			sms_send.SetPrepareCache(sendUserId, dataTable);
			return errorInfo;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0003F748 File Offset: 0x0003D948
		public static string PrepareSend(YunEdu.Model.BM_Areas area, string description, string sendUserId, DataTable receiveUsers, string content, bool isEncript = false)
		{
			DataTable dataTable = sms_send.PrepareTable();
			sms_send.ErrorCode code = sms_send.ErrorCode.Success;
			if (sms_send.IsSmsEnable(area))
			{
				if (receiveUsers != null && receiveUsers.Rows.Count > 0 && !string.IsNullOrEmpty(content))
				{
					int num = 1;
					foreach (object obj in receiveUsers.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string value = dataRow["UserId"].ToString();
						string value2 = dataRow["Name"].ToString();
						if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
						{
							string text = dataRow["Phone"].ToString();
							if (isEncript)
							{
								text = DESEncrypt.Decrypt(text);
								if (string.IsNullOrEmpty(text))
								{
									continue;
								}
							}
							else
							{
								try
								{
									if (!PageValidate.IsMobilePhone(text))
									{
										text = DESEncrypt.Decrypt(text);
									}
								}
								catch (Exception)
								{
									continue;
								}
								if (string.IsNullOrEmpty(text))
								{
									continue;
								}
							}
							if (PageValidate.IsMobilePhone(text))
							{
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2["Num"] = num;
								dataRow2["ColumnId"] = area.ColumnID;
								dataRow2["ColumnPath"] = area.ColumnPath;
								dataRow2["Module"] = 0;
								dataRow2["SendContent"] = content;
								dataRow2["SendUserId"] = sendUserId;
								dataRow2["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
								dataRow2["ReceiveUserId"] = value;
								dataRow2["ReceiverName"] = value2;
								dataRow2["Phone"] = text;
								dataRow2["IsGroupSend"] = true;
								dataRow2["Description"] = description;
								dataTable.Rows.Add(dataRow2);
								num++;
							}
						}
					}
				}
				if (!sms_send.IsExceedLimited(area.ColumnID, sendUserId, dataTable.Rows.Count))
				{
					code = sms_send.ErrorCode.OutOfLimit;
					dataTable.Rows.Clear();
				}
			}
			else
			{
				code = sms_send.ErrorCode.NotEnable;
			}
			string errorInfo = sms_send.GetErrorInfo(code);
			sms_send.SetPrepareCache(sendUserId, dataTable);
			return errorInfo;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0003F9D4 File Offset: 0x0003DBD4
		public static DataTable PrepareSendTable(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, DataTable receiveUsers, string content)
		{
			DataTable dataTable = sms_send.PrepareTable();
			if (sms_send.IsSmsEnable(area) && sms_send.IsExceedLimited(area.ColumnID, sendUserId, receiveUsers.Rows.Count) && receiveUsers != null && receiveUsers.Rows.Count > 0 && !string.IsNullOrEmpty(content))
			{
				int num = 1;
				foreach (object obj in receiveUsers.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["UserId"].ToString();
					string value = dataRow["Name"].ToString();
					if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
					{
						string text2 = dataRow["Phone"].ToString();
						if (sms_send.ValidateUserRight(module, area.ColumnID.ToString(), text, text2, content))
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["Num"] = num;
							dataRow2["ColumnId"] = area.ColumnID;
							dataRow2["ColumnPath"] = area.ColumnPath;
							dataRow2["Module"] = (int)module;
							dataRow2["SendContent"] = content;
							dataRow2["SendUserId"] = sendUserId;
							dataRow2["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
							dataRow2["ReceiveUserId"] = text;
							dataRow2["ReceiverName"] = value;
							dataRow2["Phone"] = text2;
							dataRow2["IsGroupSend"] = true;
							dataRow2["Description"] = description;
							dataTable.Rows.Add(dataRow2);
							num++;
						}
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0003FBFC File Offset: 0x0003DDFC
		public static bool SendMessage(DataTable sendList)
		{
			bool flag = false;
			if (sendList != null && sendList.Rows.Count > 0)
			{
				int num = int.Parse(sendList.Rows[0]["ColumnId"].ToString());
				string columnPath = sendList.Rows[0]["ColumnPath"].ToString();
				if (sms_send.IsSmsEnable(num, columnPath))
				{
					string md = sms_send.GetMD5(sms_send._sn + sms_send._pwd);
					string g = sendList.Rows[0]["SendUserId"].ToString();
					string sendUserName = sendList.Rows[0]["SendUserName"].ToString();
					bool flag2 = bool.Parse(sendList.Rows[0]["IsGroupSend"].ToString());
					string description = sendList.Rows[0]["Description"].ToString();
					CodeTable.PaymentModule paymentModule = (CodeTable.PaymentModule)Enum.Parse(typeof(CodeTable.PaymentModule), sendList.Rows[0]["Module"].ToString());
					YunEdu.BLL.SMS_Records sms_Records = new YunEdu.BLL.SMS_Records();
					YunEdu.Model.SMS_Records sms_Records2 = new YunEdu.Model.SMS_Records();
					YunEdu.BLL.SMS_Records_Detail sms_Records_Detail = new YunEdu.BLL.SMS_Records_Detail();
					sms_Records2.ColumnId = new int?(num);
					sms_Records2.ColumnPath = columnPath;
					sms_Records2.Description = description;
					sms_Records2.SendTime = new DateTime?(DateTime.Now);
					sms_Records2.SendUserId = new Guid(g);
					sms_Records2.SendUserName = sendUserName;
					YunEdu.Model.SMS_Records sms_Records3 = sms_Records2;
					int num2 = (int)paymentModule;
					sms_Records3.Module = num2.ToString();
					if (flag2)
					{
						string text = sendList.Rows[0]["SendContent"].ToString();
						text += sms_send._sign;
						List<string> list = new List<string>();
						foreach (object obj in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["Phone"].ToString());
						}
						if (list.Count <= 0)
						{
							return flag;
						}
						string mobiles = string.Join(",", list);
						flag = sms_common.SendMessage(sms_send._sn, md, mobiles, text, "", "", "");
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
						using (IEnumerator enumerator2 = sendList.Rows.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								DataRow dataRow2 = (DataRow)obj2;
								string g2 = dataRow2["ReceiveUserId"].ToString();
								string name = dataRow2["ReceiverName"].ToString();
								string phone = dataRow2["Phone"].ToString();
								sms_Records_Detail.Add(new YunEdu.Model.SMS_Records_Detail
								{
									ColumnId = new int?(num),
									ColumnPath = columnPath,
									Name = name,
									Phone = phone,
									RecordId = guid,
									SendContent = text,
									SendStatus = sms_Records2.SendStatus,
									UserId = new Guid(g2)
								});
							}
							return flag;
						}
					}
					Guid guid2 = Guid.NewGuid();
					sms_Records2.Id = guid2;
					sms_Records.Add(sms_Records2);
					int num3 = 0;
					int num4 = 0;
					foreach (object obj3 in sendList.Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						string g3 = dataRow3["ReceiveUserId"].ToString();
						string name2 = dataRow3["ReceiverName"].ToString();
						string text2 = dataRow3["Phone"].ToString();
						string text3 = dataRow3["SendContent"].ToString();
						text3 += sms_send._sign;
						flag = sms_common.SendMessage(sms_send._sn, md, text2, text3, "", "", "");
						YunEdu.Model.SMS_Records_Detail sms_Records_Detail2 = new YunEdu.Model.SMS_Records_Detail();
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
						sms_Records_Detail2.Name = name2;
						sms_Records_Detail2.Phone = text2;
						sms_Records_Detail2.RecordId = guid2;
						sms_Records_Detail2.SendContent = text3;
						sms_Records_Detail2.UserId = new Guid(g3);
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
			return flag;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000401DC File Offset: 0x0003E3DC
		public static bool SendMessageNoValidate(YunEdu.Model.BM_Areas modelArea, DataTable sendList)
		{
			bool flag = false;
			if (sendList != null && sendList.Rows.Count > 0)
			{
				int num = int.Parse(sendList.Rows[0]["ColumnId"].ToString());
				string columnPath = sendList.Rows[0]["ColumnPath"].ToString();
				if (sms_send.IsSmsEnable(num, columnPath))
				{
					string md = sms_send.GetMD5(sms_send._sn + sms_send._pwd);
					string g = sendList.Rows[0]["SendUserId"].ToString();
					string text = sendList.Rows[0]["SendUserName"].ToString();
					bool flag2 = bool.Parse(sendList.Rows[0]["IsGroupSend"].ToString());
					string str = sendList.Rows[0]["Description"].ToString();
					CodeTable.PaymentModule paymentModule = (CodeTable.PaymentModule)Enum.Parse(typeof(CodeTable.PaymentModule), sendList.Rows[0]["Module"].ToString());
					YunEdu.BLL.SMS_Records sms_Records = new YunEdu.BLL.SMS_Records();
					YunEdu.Model.SMS_Records sms_Records2 = new YunEdu.Model.SMS_Records();
					YunEdu.BLL.SMS_Records_Detail sms_Records_Detail = new YunEdu.BLL.SMS_Records_Detail();
					sms_Records2.ColumnId = new int?(num);
					sms_Records2.ColumnPath = columnPath;
					sms_Records2.Description = text + "同学：" + str;
					sms_Records2.SendTime = new DateTime?(DateTime.Now);
					sms_Records2.SendUserId = new Guid(g);
					sms_Records2.SendUserName = text;
					YunEdu.Model.SMS_Records sms_Records3 = sms_Records2;
					int num2 = (int)paymentModule;
					sms_Records3.Module = num2.ToString();
					YunEdu.BLL.SMS_Config sms_Config = new YunEdu.BLL.SMS_Config();
					YunEdu.Model.SMS_Config model = sms_Config.GetModel(num, columnPath);
					if (model != null)
					{
						sms_send._sign = model.SignName;
					}
					if (flag2)
					{
						string text2 = sendList.Rows[0]["SendContent"].ToString();
						text2 += sms_send._sign;
						List<string> list = new List<string>();
						foreach (object obj in sendList.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["Phone"].ToString());
						}
						if (list.Count <= 0)
						{
							return flag;
						}
						string mobiles = string.Join(",", list);
						flag = sms_common.SendMessage(sms_send._sn, md, mobiles, text2, "", "", "");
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
						using (IEnumerator enumerator2 = sendList.Rows.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								DataRow dataRow2 = (DataRow)obj2;
								string g2 = dataRow2["ReceiveUserId"].ToString();
								string name = dataRow2["ReceiverName"].ToString();
								string phone = dataRow2["Phone"].ToString();
								sms_Records_Detail.Add(new YunEdu.Model.SMS_Records_Detail
								{
									ColumnId = new int?(num),
									ColumnPath = columnPath,
									Name = name,
									Phone = phone,
									RecordId = guid,
									SendContent = text2,
									SendStatus = sms_Records2.SendStatus,
									UserId = new Guid(g2)
								});
							}
							return flag;
						}
					}
					Guid guid2 = Guid.NewGuid();
					sms_Records2.Id = guid2;
					sms_Records.Add(sms_Records2);
					int num3 = 0;
					int num4 = 0;
					foreach (object obj3 in sendList.Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						string g3 = dataRow3["ReceiveUserId"].ToString();
						string name2 = dataRow3["ReceiverName"].ToString();
						string text3 = dataRow3["Phone"].ToString();
						string text4 = dataRow3["SendContent"].ToString();
						text4 += sms_send._sign;
						flag = sms_common.SendMessage(sms_send._sn, md, text3, text4, "", "", "");
						YunEdu.Model.SMS_Records_Detail sms_Records_Detail2 = new YunEdu.Model.SMS_Records_Detail();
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
						sms_Records_Detail2.Name = name2;
						sms_Records_Detail2.Phone = text3;
						sms_Records_Detail2.RecordId = guid2;
						sms_Records_Detail2.SendContent = text4;
						sms_Records_Detail2.UserId = new Guid(g3);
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
			return flag;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000407EC File Offset: 0x0003E9EC
		public static bool SendNoValidate(CodeTable.PaymentModule module, string description, YunEdu.Model.BM_Areas area, string sendUserId, string receiveUserId, string receiverName, string phone, string content)
		{
			bool result = false;
			DataTable dataTable = sms_send.PrepareTable();
			if (sms_send.IsSmsEnable(area) && !string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(content))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Num"] = 1;
				dataRow["ColumnId"] = area.ColumnID;
				dataRow["ColumnPath"] = area.ColumnPath;
				dataRow["Module"] = (int)module;
				dataRow["SendContent"] = content;
				dataRow["SendUserId"] = sendUserId;
				dataRow["SendUserName"] = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(sendUserId));
				dataRow["ReceiveUserId"] = receiveUserId;
				dataRow["ReceiverName"] = receiverName;
				dataRow["Phone"] = phone;
				dataRow["IsGroupSend"] = false;
				dataRow["Description"] = description;
				dataTable.Rows.Add(dataRow);
			}
			if (dataTable.Rows.Count > 0)
			{
				result = sms_send.SendMessage(dataTable);
			}
			return result;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00040910 File Offset: 0x0003EB10
		public static bool Send(CodeTable.PaymentModule module, YunEdu.Model.BM_Areas area, string sendUserId, string receiveUserId, string receiverName, string phone, string content)
		{
			return false;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00040920 File Offset: 0x0003EB20
		public static bool Send(CodeTable.PaymentModule module, YunEdu.Model.BM_Areas area, string sendUserId, DataTable receiveUsers, string content, bool isEncript = false)
		{
			return false;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00040930 File Offset: 0x0003EB30
		public static bool Send(YunEdu.Model.BM_Areas area, string sendUserId, DataTable receiveUsers, string content, bool isEncript = false)
		{
			return false;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00040940 File Offset: 0x0003EB40
		private static string ExcuteApi(string url)
		{
			string result = null;
			if (url == null || url.Trim().ToString() == "")
			{
				return result;
			}
			string requestUriString = url.Trim().ToString();
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				httpWebRequest.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.1)";
				httpWebRequest.Method = "GET";
				httpWebRequest.Timeout = 1800000;
				WebResponse response = httpWebRequest.GetResponse();
				Stream responseStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream, Encoding.Default);
				result = streamReader.ReadToEnd();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000409E4 File Offset: 0x0003EBE4
		public static bool ValidateUserRight(CodeTable.PaymentModule module, string columnId, string userId, object phone, string content)
		{
			bool result = false;
			YunEdu.BLL.WX_Users wx_Users = new YunEdu.BLL.WX_Users();
			if (!wx_Users.IsUserConcern(new Guid(userId)))
			{
				DateTime now = DateTime.Now;
				if (PageValidate.IsMobilePhone(phone))
				{
					YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
					string moduleCode = string.Format("{0:d2}", (int)module);
					YunEdu.Model.Payment_Module model = payment_Module.GetModel(moduleCode);
					if (model != null && model.IsEnable)
					{
						if (module == CodeTable.PaymentModule.Salary)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.Score)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.Homeworks)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.SchoolNotes)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.GongWen)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.ClassNotes)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.Registration)
						{
							result = true;
						}
						else if (module == CodeTable.PaymentModule.TCSBMResult)
						{
							result = true;
						}
						else
						{
							YunEdu.BLL.SMS_BuyModule sms_BuyModule = new YunEdu.BLL.SMS_BuyModule();
							YunEdu.BLL.SMS_Records_Detail sms_Records_Detail = new YunEdu.BLL.SMS_Records_Detail();
							YunEdu.Model.SMS_BuyModule model2 = sms_BuyModule.GetModel(model.Id, new Guid(userId));
							if (model2 != null)
							{
								if (now >= model2.EffectiveStartTime.Value && now <= model2.EffectiveEndTime.Value)
								{
									int recordCount = sms_Records_Detail.GetRecordCount(string.Concat(new string[]
									{
										"ColumnId=",
										columnId,
										" and UserId='",
										userId,
										"' and SendContent='",
										content,
										"'"
									}));
									if (recordCount <= 0)
									{
										result = true;
									}
								}
							}
							else if (model.IsTry)
							{
								YunEdu.BLL.SMS_TryModule sms_TryModule = new YunEdu.BLL.SMS_TryModule();
								YunEdu.Model.SMS_TryModule model3 = sms_TryModule.GetModel(model.Id, new Guid(userId));
								if (model3 != null && now >= model3.TryStartTime.Value && now <= model3.TryEndTime.Value && model3.TryUsedTimes.Value < model3.TryTimes.Value)
								{
									int recordCount2 = sms_Records_Detail.GetRecordCount(string.Concat(new string[]
									{
										"ColumnId=",
										columnId,
										" and UserId='",
										userId,
										"' and SendContent='",
										content,
										"'"
									}));
									if (recordCount2 <= 0)
									{
										result = true;
										model3.TryUsedTimes = ((model3.TryUsedTimes == null) ? new int?(1) : (model3.TryUsedTimes + 1));
										new YunEdu.BLL.SMS_TryModule().Update(model3);
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00040CA0 File Offset: 0x0003EEA0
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

		// Token: 0x060003A1 RID: 929 RVA: 0x00040D00 File Offset: 0x0003EF00
		public static bool IsSmsEnable(YunEdu.Model.BM_Areas area)
		{
			YunEdu.BLL.SMS_Config sms_Config = new YunEdu.BLL.SMS_Config();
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

		// Token: 0x060003A2 RID: 930 RVA: 0x00040DF8 File Offset: 0x0003EFF8
		private static bool IsSmsEnable(int columnId, string columnPath)
		{
			YunEdu.BLL.SMS_Config sms_Config = new YunEdu.BLL.SMS_Config();
			bool result = false;
			YunEdu.Model.SMS_Config model = sms_Config.GetModel(columnId, columnPath);
			if (model != null && model.IsEnable)
			{
				result = true;
				sms_send._sn = model.Account;
				sms_send._pwd = DESEncrypt.Decrypt(model.Password, "t@oZh1#888~");
				sms_send._sign = model.SignName;
			}
			return result;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00040E50 File Offset: 0x0003F050
		private static bool IsExceedLimited(int columnId, string userId, int currentSendCount)
		{
			YunEdu.BLL.SMS_User_Config sms_User_Config = new YunEdu.BLL.SMS_User_Config();
			YunEdu.BLL.SMS_Records sms_Records = new YunEdu.BLL.SMS_Records();
			bool result = false;
			YunEdu.Model.SMS_User_Config model = sms_User_Config.GetModel(columnId, new Guid(userId));
			if (model != null && model.MaxCount != null)
			{
				int sendCount = sms_Records.GetSendCount(columnId, new Guid(userId));
				if (sendCount + currentSendCount <= model.MaxCount.Value)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00040EB4 File Offset: 0x0003F0B4
		private static string GetErrorInfo(sms_send.ErrorCode code)
		{
			string result = string.Empty;
			switch (code)
			{
			case sms_send.ErrorCode.NotEnable:
				result = "当前用户所在地区未开启短信模块！";
				break;
			case sms_send.ErrorCode.OutOfLimit:
				result = "当前用户已超出当天短信发送限制次数！";
				break;
			}
			return result;
		}

		// Token: 0x0400074E RID: 1870
		private static string _sn = string.Empty;

		// Token: 0x0400074F RID: 1871
		private static string _pwd = string.Empty;

		// Token: 0x04000750 RID: 1872
		private static string _sign = string.Empty;

		// Token: 0x02000096 RID: 150
		private enum ErrorCode
		{
			// Token: 0x04000752 RID: 1874
			NotEnable,
			// Token: 0x04000753 RID: 1875
			OutOfLimit,
			// Token: 0x04000754 RID: 1876
			Success
		}
	}
}
