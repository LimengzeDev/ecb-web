using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Newtonsoft.Json;
using OA.Model;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace OA.BLL
{
	// Token: 0x02000018 RID: 24
	public class OA_Flow_InApproval
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00011D9C File Offset: 0x0000FF9C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_InApproval");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00011DFC File Offset: 0x0000FFFC
		public bool Add(OA_Flow_InApproval model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_InApproval(");
			stringBuilder.Append("Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title,applyId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CheckUser,@FlowGroupId,@FlowCode,@LastEditor,@LastEditTime,@Checktype,@Carboncopy,@Title,@applyId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckUser", SqlDbType.NVarChar, -1),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Checktype", SqlDbType.Int, 4),
				new SqlParameter("@Carboncopy", SqlDbType.NVarChar, -1),
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@applyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.CheckUser;
			array[2].Value = model.FlowGroupId;
			array[3].Value = model.FlowCode;
			array[4].Value = model.LastEditor;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.Checktype;
			array[7].Value = model.Carboncopy;
			array[8].Value = model.Title;
			array[9].Value = model.applyId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00011FB8 File Offset: 0x000101B8
		public bool Update(OA_Flow_InApproval model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_InApproval set ");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("Checktype=@Checktype,");
			stringBuilder.Append("Carboncopy=@Carboncopy,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("applyId=@applyId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckUser", SqlDbType.NVarChar, -1),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Checktype", SqlDbType.Int, 4),
				new SqlParameter("@Carboncopy", SqlDbType.NVarChar, -1),
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@applyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CheckUser;
			array[1].Value = model.FlowGroupId;
			array[2].Value = model.FlowCode;
			array[3].Value = model.LastEditor;
			array[4].Value = model.LastEditTime;
			array[5].Value = model.Checktype;
			array[6].Value = model.Carboncopy;
			array[7].Value = model.Title;
			array[8].Value = model.applyId;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000121BC File Offset: 0x000103BC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_InApproval ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00012224 File Offset: 0x00010424
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_InApproval ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00012270 File Offset: 0x00010470
		public OA_Flow_InApproval GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title,applyId from OA_Flow_InApproval ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow_InApproval();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00012310 File Offset: 0x00010510
		public OA_Flow_InApproval DataRowToModel(DataRow row)
		{
			OA_Flow_InApproval oa_Flow_InApproval = new OA_Flow_InApproval();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_InApproval.Id = new Guid(row["Id"].ToString());
				}
				if (row["CheckUser"] != null)
				{
					oa_Flow_InApproval.CheckUser = row["CheckUser"].ToString();
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					oa_Flow_InApproval.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					oa_Flow_InApproval.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					oa_Flow_InApproval.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					oa_Flow_InApproval.LastEditTime = DateTime.Parse(row["LastEditTime"].ToString());
				}
				if (row["Checktype"] != null && row["Checktype"].ToString() != "")
				{
					oa_Flow_InApproval.Checktype = int.Parse(row["Checktype"].ToString());
				}
				if (row["Carboncopy"] != null)
				{
					oa_Flow_InApproval.Carboncopy = row["Carboncopy"].ToString();
				}
				if (row["Title"] != null)
				{
					oa_Flow_InApproval.Title = row["Title"].ToString();
				}
				if (row["applyId"] != null && row["applyId"].ToString() != "")
				{
					oa_Flow_InApproval.applyId = new Guid(row["applyId"].ToString());
				}
			}
			return oa_Flow_InApproval;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00012550 File Offset: 0x00010750
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title,applyId ");
			stringBuilder.Append(" FROM OA_Flow_InApproval ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000125AC File Offset: 0x000107AC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title,applyId ");
			stringBuilder.Append(" FROM OA_Flow_InApproval ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00012644 File Offset: 0x00010844
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_InApproval ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000126A0 File Offset: 0x000108A0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_InApproval T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00012754 File Offset: 0x00010954
		public string[] getcheckUser(Guid flowId, string flowcode, Guid applyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT a.CheckUser FROM OA_Flow_InApproval a LEFT JOIN OA_Flow_ApplyInfo c on c.FlowGroupId=a.FlowGroupId AND c.FlowCode=a.FlowCode ");
			stringBuilder.Append(" WHERE a.FlowGroupId=@flowId AND a.FlowCode=@flowcode and a.applyId=@applyId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@flowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@flowcode", SqlDbType.NVarChar, 3),
				new SqlParameter("@applyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = flowId;
			array[1].Value = flowcode;
			array[2].Value = applyId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<Reciver> list = new List<Reciver>();
			List<string> list2 = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				string text = dataSet.Tables[0].Rows[0]["CheckUser"].ToString();
				foreach (string text2 in text.Split(new char[]
				{
					'|'
				}))
				{
					if (text2 != "")
					{
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(text2));
						if (model != null)
						{
							list2.Add(model.CName);
							list.Add(new Reciver
							{
								Name = model.CName,
								UserId = text2
							});
						}
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}) + ",";
			}
			return array2;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00012924 File Offset: 0x00010B24
		public bool Deletebyapplyid(Guid applyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_InApproval ");
			stringBuilder.Append(" where applyId=@applyId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@applyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = applyId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
