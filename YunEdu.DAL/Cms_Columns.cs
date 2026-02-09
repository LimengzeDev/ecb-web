using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000008 RID: 8
	public class Cms_Columns
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00007A50 File Offset: 0x00006A50
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnID", "Cms_Columns");
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007A74 File Offset: 0x00006A74
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Cms_Columns_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007AD4 File Offset: 0x00006AD4
		public bool Add(Cms_Columns model, int schoolId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnIntro", SqlDbType.Text),
				new SqlParameter("@ColumnPic", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrlTarget", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnDock", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentNum", SqlDbType.Int),
				new SqlParameter("@ColumnType", SqlDbType.Int),
				new SqlParameter("@SubColumnId", SqlDbType.Int),
				new SqlParameter("@IsRelated", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowDatetime", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnSpace", SqlDbType.Int, 4),
				new SqlParameter("@ListStyle", SqlDbType.Int),
				new SqlParameter("@SiteAreaId", SqlDbType.Int)
			};
			array[0].Value = model.ColumnName;
			array[1].Value = model.ParentID;
			array[2].Value = model.ColumnIntro;
			array[3].Value = model.ColumnPic;
			array[4].Value = model.ColumnUrl;
			array[5].Value = model.ColumnUrlTarget;
			array[6].Value = model.ColumnStyle;
			array[7].Value = model.ColumnDock;
			array[8].Value = model.ContentNum;
			array[9].Value = model.ColumnType;
			array[10].Value = model.SubColumnId;
			array[11].Value = model.IsRelated;
			array[12].Value = model.IsShowDatetime;
			array[13].Value = model.ColumnSpace;
			array[14].Value = model.ListStyle;
			array[15].Value = schoolId;
			int num;
			DbHelperSQL.RunProcedure("UP_Cms_Columns_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007D30 File Offset: 0x00006D30
		public bool Update(Cms_Columns model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnIntro", SqlDbType.Text),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPic", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrlTarget", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnDock", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentNum", SqlDbType.Int),
				new SqlParameter("@ColumnOrderId", SqlDbType.Int),
				new SqlParameter("@ColumnType", SqlDbType.Int),
				new SqlParameter("@SubColumnId", SqlDbType.Int),
				new SqlParameter("@SubAppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRelated", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowDatetime", SqlDbType.Bit, 1),
				new SqlParameter("@CountNum", SqlDbType.Int),
				new SqlParameter("@ColumnSpace", SqlDbType.Int, 4),
				new SqlParameter("@ColumnAd", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnAdCode", SqlDbType.Text),
				new SqlParameter("@ColumnAdLoc", SqlDbType.Int, 4),
				new SqlParameter("@ColumnUpdateTime", SqlDbType.DateTime),
				new SqlParameter("@ListStyle", SqlDbType.Int)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnName;
			array[2].Value = model.ParentID;
			array[3].Value = model.ColumnIntro;
			array[4].Value = model.ApplicationId;
			array[5].Value = model.ColumnPic;
			array[6].Value = model.ColumnUrl;
			array[7].Value = model.ColumnUrlTarget;
			array[8].Value = model.ColumnStyle;
			array[9].Value = model.ColumnDock;
			array[10].Value = model.ContentNum;
			array[11].Value = model.ColumnOrderId;
			array[12].Value = model.ColumnType;
			array[13].Value = model.SubColumnId;
			array[14].Value = model.SubAppId;
			array[15].Value = model.IsRelated;
			array[16].Value = model.IsShowDatetime;
			array[17].Value = model.CountNum;
			array[18].Value = model.ColumnSpace;
			array[19].Value = model.ColumnAd;
			array[20].Value = model.ColumnAdCode;
			array[21].Value = model.ColumnAdLoc;
			array[22].Value = model.ColumnUpdateTime;
			array[23].Value = model.ListStyle;
			int num;
			DbHelperSQL.RunProcedure("UP_Cms_Columns_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000080B8 File Offset: 0x000070B8
		public bool Delete(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num;
			DbHelperSQL.RunProcedure("UP_Cms_Columns_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00008114 File Offset: 0x00007114
		public Cms_Columns GetModelByColumnName(Guid ApplicationId, string ColumnName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnName", SqlDbType.VarChar, 100)
			};
			array[0].Value = ApplicationId;
			array[1].Value = ColumnName;
			Cms_Columns cms_Columns = new Cms_Columns();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Cms_Columns_GetModelByColumnName", array, "ds", null);
			Cms_Columns result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				cms_Columns.ColumnName = dataSet.Tables[0].Rows[0]["ColumnName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					cms_Columns.ParentID = int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString());
				}
				cms_Columns.ColumnIntro = dataSet.Tables[0].Rows[0]["ColumnIntro"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					cms_Columns.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				cms_Columns.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				cms_Columns.ColumnPic = dataSet.Tables[0].Rows[0]["ColumnPic"].ToString();
				cms_Columns.ColumnUrl = dataSet.Tables[0].Rows[0]["ColumnUrl"].ToString();
				cms_Columns.ColumnUrlTarget = dataSet.Tables[0].Rows[0]["ColumnUrlTarget"].ToString();
				cms_Columns.ColumnDock = dataSet.Tables[0].Rows[0]["ColumnDock"].ToString();
				cms_Columns.ColumnStyle = dataSet.Tables[0].Rows[0]["ColumnStyle"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					cms_Columns.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					cms_Columns.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ContentNum"].ToString() != "")
				{
					cms_Columns.ContentNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ContentNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CountNum"].ToString() != "")
				{
					cms_Columns.CountNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CountNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					cms_Columns.ColumnOrder = int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ListStyle"].ToString() != "")
				{
					cms_Columns.ListStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ListStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnType"].ToString() != "")
				{
					cms_Columns.ColumnType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnType"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["SubAppId"].ToString() != "")
				{
					cms_Columns.SubAppId = new Guid(dataSet.Tables[0].Rows[0]["SubAppId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubColumnId"].ToString() != "")
				{
					cms_Columns.SubColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["SubColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRelated"].ToString().ToLower() == "true")
					{
						cms_Columns.IsRelated = true;
					}
					else
					{
						cms_Columns.IsRelated = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString().ToLower() == "true")
					{
						cms_Columns.IsShowDatetime = true;
					}
					else
					{
						cms_Columns.IsShowDatetime = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					cms_Columns.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnSpace"].ToString() != "")
				{
					cms_Columns.ColumnSpace = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnSpace"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnAd"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["ColumnAd"].ToString() == "1" || dataSet.Tables[0].Rows[0]["ColumnAd"].ToString().ToLower() == "true")
					{
						cms_Columns.ColumnAd = true;
					}
					else
					{
						cms_Columns.ColumnAd = false;
					}
				}
				cms_Columns.ColumnAdCode = dataSet.Tables[0].Rows[0]["ColumnAdCode"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnAdLoc"].ToString() != "")
				{
					cms_Columns.ColumnAdLoc = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnAdLoc"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnUpdateTime"].ToString() != "")
				{
					cms_Columns.ColumnUpdateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ColumnUpdateTime"].ToString()));
				}
				result = cms_Columns;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00008C34 File Offset: 0x00007C34
		public Cms_Columns GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			Cms_Columns cms_Columns = new Cms_Columns();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Cms_Columns_GetModel", array, "ds", null);
			Cms_Columns result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				cms_Columns.ColumnName = dataSet.Tables[0].Rows[0]["ColumnName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					cms_Columns.ParentID = int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString());
				}
				cms_Columns.ColumnIntro = dataSet.Tables[0].Rows[0]["ColumnIntro"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					cms_Columns.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				cms_Columns.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				cms_Columns.ColumnPic = dataSet.Tables[0].Rows[0]["ColumnPic"].ToString();
				cms_Columns.ColumnUrl = dataSet.Tables[0].Rows[0]["ColumnUrl"].ToString();
				cms_Columns.ColumnUrlTarget = dataSet.Tables[0].Rows[0]["ColumnUrlTarget"].ToString();
				cms_Columns.ColumnDock = dataSet.Tables[0].Rows[0]["ColumnDock"].ToString();
				cms_Columns.ColumnStyle = dataSet.Tables[0].Rows[0]["ColumnStyle"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					cms_Columns.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					cms_Columns.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ContentNum"].ToString() != "")
				{
					cms_Columns.ContentNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ContentNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					cms_Columns.ColumnOrder = int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ListStyle"].ToString() != "")
				{
					cms_Columns.ListStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ListStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnType"].ToString() != "")
				{
					cms_Columns.ColumnType = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnType"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["SubAppId"].ToString() != "")
				{
					cms_Columns.SubAppId = new Guid(dataSet.Tables[0].Rows[0]["SubAppId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubColumnId"].ToString() != "")
				{
					cms_Columns.SubColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["SubColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRelated"].ToString().ToLower() == "true")
					{
						cms_Columns.IsRelated = true;
					}
					else
					{
						cms_Columns.IsRelated = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsShowDatetime"].ToString().ToLower() == "true")
					{
						cms_Columns.IsShowDatetime = true;
					}
					else
					{
						cms_Columns.IsShowDatetime = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					cms_Columns.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ContentNum"].ToString() != "")
				{
					cms_Columns.ContentNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ContentNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CountNum"].ToString() != "")
				{
					cms_Columns.CountNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CountNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnSpace"].ToString() != "")
				{
					cms_Columns.ColumnSpace = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnSpace"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnAd"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["ColumnAd"].ToString() == "1" || dataSet.Tables[0].Rows[0]["ColumnAd"].ToString().ToLower() == "true")
					{
						cms_Columns.ColumnAd = true;
					}
					else
					{
						cms_Columns.ColumnAd = false;
					}
				}
				cms_Columns.ColumnAdCode = dataSet.Tables[0].Rows[0]["ColumnAdCode"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnAdLoc"].ToString() != "")
				{
					cms_Columns.ColumnAdLoc = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnAdLoc"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnUpdateTime"].ToString() != "")
				{
					cms_Columns.ColumnUpdateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ColumnUpdateTime"].ToString()));
				}
				result = cms_Columns;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000097A8 File Offset: 0x000087A8
		public Cms_Columns DataRowToModel(DataRow row)
		{
			Cms_Columns cms_Columns = new Cms_Columns();
			if (row != null)
			{
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					cms_Columns.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnName"] != null)
				{
					cms_Columns.ColumnName = row["ColumnName"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					cms_Columns.ParentID = int.Parse(row["ParentID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					cms_Columns.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnDepth"] != null && row["ColumnDepth"].ToString() != "")
				{
					cms_Columns.ColumnDepth = new int?(int.Parse(row["ColumnDepth"].ToString()));
				}
				if (row["ColumnOrder"] != null && row["ColumnOrder"].ToString() != "")
				{
					cms_Columns.ColumnOrder = int.Parse(row["ColumnOrder"].ToString());
				}
				if (row["ColumnIntro"] != null)
				{
					cms_Columns.ColumnIntro = row["ColumnIntro"].ToString();
				}
				if (row["ApplicationId"] != null && row["ApplicationId"].ToString() != "")
				{
					cms_Columns.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["ColumnPic"] != null)
				{
					cms_Columns.ColumnPic = row["ColumnPic"].ToString();
				}
				if (row["ColumnUrl"] != null)
				{
					cms_Columns.ColumnUrl = row["ColumnUrl"].ToString();
				}
				if (row["ColumnUrlTarget"] != null)
				{
					cms_Columns.ColumnUrlTarget = row["ColumnUrlTarget"].ToString();
				}
				if (row["ChildNum"] != null && row["ChildNum"].ToString() != "")
				{
					cms_Columns.ChildNum = new int?(int.Parse(row["ChildNum"].ToString()));
				}
				if (row["CountNum"] != null && row["CountNum"].ToString() != "")
				{
					cms_Columns.CountNum = new int?(int.Parse(row["CountNum"].ToString()));
				}
				if (row["ColumnStyle"] != null)
				{
					cms_Columns.ColumnStyle = row["ColumnStyle"].ToString();
				}
				if (row["ColumnDock"] != null)
				{
					cms_Columns.ColumnDock = row["ColumnDock"].ToString();
				}
				if (row["ContentNum"] != null && row["ContentNum"].ToString() != "")
				{
					cms_Columns.ContentNum = new int?(int.Parse(row["ContentNum"].ToString()));
				}
				if (row["ListStyle"] != null && row["ListStyle"].ToString() != "")
				{
					cms_Columns.ListStyle = new int?(int.Parse(row["ListStyle"].ToString()));
				}
				if (row["ColumnType"] != null && row["ColumnType"].ToString() != "")
				{
					cms_Columns.ColumnType = new int?(int.Parse(row["ColumnType"].ToString()));
				}
				if (row["SubColumnId"] != null && row["SubColumnId"].ToString() != "")
				{
					cms_Columns.SubColumnId = new int?(int.Parse(row["SubColumnId"].ToString()));
				}
				if (row["IsRelated"] != null && row["IsRelated"].ToString() != "")
				{
					if (row["IsRelated"].ToString() == "1" || row["IsRelated"].ToString().ToLower() == "true")
					{
						cms_Columns.IsRelated = true;
					}
					else
					{
						cms_Columns.IsRelated = false;
					}
				}
				if (row["SubAppId"] != null && row["SubAppId"].ToString() != "")
				{
					cms_Columns.SubAppId = new Guid(row["SubAppId"].ToString());
				}
				if (row["IsShowDatetime"] != null && row["IsShowDatetime"].ToString() != "")
				{
					if (row["IsShowDatetime"].ToString() == "1" || row["IsShowDatetime"].ToString().ToLower() == "true")
					{
						cms_Columns.IsShowDatetime = true;
					}
					else
					{
						cms_Columns.IsShowDatetime = false;
					}
				}
				if (row["ColumnSpace"] != null && row["ColumnSpace"].ToString() != "")
				{
					cms_Columns.ColumnSpace = new int?(int.Parse(row["ColumnSpace"].ToString()));
				}
				if (row["ColumnAd"] != null && row["ColumnAd"].ToString() != "")
				{
					if (row["ColumnAd"].ToString() == "1" || row["ColumnAd"].ToString().ToLower() == "true")
					{
						cms_Columns.ColumnAd = true;
					}
					else
					{
						cms_Columns.ColumnAd = false;
					}
				}
				if (row["ColumnAdCode"] != null)
				{
					cms_Columns.ColumnAdCode = row["ColumnAdCode"].ToString();
				}
				if (row["ColumnAdLoc"] != null && row["ColumnAdLoc"].ToString() != "")
				{
					cms_Columns.ColumnAdLoc = new int?(int.Parse(row["ColumnAdLoc"].ToString()));
				}
				if (row["ColumnUpdateTime"] != null && row["ColumnUpdateTime"].ToString() != "")
				{
					cms_Columns.ColumnUpdateTime = new DateTime?(DateTime.Parse(row["ColumnUpdateTime"].ToString()));
				}
			}
			return cms_Columns;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00009FE4 File Offset: 0x00008FE4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnID,ColumnName,ParentID,ColumnPath,ColumnDepth,ColumnOrder,ColumnIntro,ApplicationId,ColumnPic,ColumnUrl,ColumnUrlTarget,ChildNum,CountNum,ColumnStyle,ColumnDock,ContentNum,ListStyle,ColumnType,SubColumnId,IsRelated,SubAppId,IsShowDatetime,ColumnSpace,ColumnAd,ColumnAdCode,ColumnAdLoc,ColumnUpdateTime ");
			stringBuilder.Append(" FROM Cms_Columns ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000A04C File Offset: 0x0000904C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnID,ColumnName,ParentID,ColumnPath,ColumnDepth,ColumnOrder,ColumnIntro,ApplicationId,ColumnPic,ColumnUrl,ColumnUrlTarget,ChildNum,CountNum,ColumnStyle,ColumnDock,ContentNum,ListStyle,ColumnType,SubColumnId,IsRelated,SubAppId,IsShowDatetime,ColumnSpace,ColumnAd,ColumnAdCode,ColumnAdLoc,ColumnUpdateTime ");
			stringBuilder.Append(" FROM Cms_Columns ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000A0F8 File Offset: 0x000090F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Cms_Columns ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000A16C File Offset: 0x0000916C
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
				stringBuilder.Append("order by T.ColumnDock desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Cms_Columns T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000A230 File Offset: 0x00009230
		public bool MoveUpOrDown(int ColumnID, int up_down)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@UpOrDown", SqlDbType.Bit, 1)
			};
			array[0].Value = ColumnID;
			array[1].Value = up_down;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Cms_Columns_MoveUpDown", array, out num2, null);
			return num2 > 0;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000A2B0 File Offset: 0x000092B0
		public bool MoveDown(int ColumnID)
		{
			return this.MoveUpOrDown(ColumnID, 1);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000A2CC File Offset: 0x000092CC
		public bool MoveUp(int ColumnID)
		{
			return this.MoveUpOrDown(ColumnID, 0);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000A2E8 File Offset: 0x000092E8
		public Guid GetSiteId(int schoolId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteAreaId", SqlDbType.Int, 4)
			};
			array[0].Value = schoolId;
			string sqlstring = "select SiteId from dbo.Cms_Sites a where a.SiteAreaId=@SiteAreaId";
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			Guid result;
			if (single == null)
			{
				result = Guid.Empty;
			}
			else
			{
				result = new Guid(single.ToString());
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000A358 File Offset: 0x00009358
		public int GetSchoolId(Guid siteId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = siteId;
			string sqlstring = "select SiteAreaId from dbo.Cms_Sites a where a.SiteId=@SiteId";
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = int.Parse(single.ToString());
			}
			return result;
		}
	}
}
