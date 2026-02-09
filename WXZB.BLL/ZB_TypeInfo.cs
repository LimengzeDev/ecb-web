using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200001A RID: 26
	public class ZB_TypeInfo
	{
		// Token: 0x06000161 RID: 353 RVA: 0x00018B98 File Offset: 0x00016D98
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "ZB_TypeInfo");
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00018BBC File Offset: 0x00016DBC
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_TypeInfo");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00018C20 File Offset: 0x00016E20
		public int Add(ZB_TypeInfo model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsPublish", SqlDbType.Bit, 1),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@TypeDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Units", SqlDbType.NVarChar, 20),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.Int, 4),
				new SqlParameter("@ModelSize", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.TypeName;
			array[1].Value = model.TypeCode;
			array[2].Value = model.GroupCode;
			array[3].Value = model.IsPublish;
			array[4].Value = model.ParentID;
			array[5].Value = model.TypeDesc;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnId;
			array[8].Value = model.Units;
			array[9].Value = model.Price;
			array[10].Value = model.EduStageCode;
			array[11].Value = model.CreateTime;
			array[12].Value = model.CreateUser;
			array[13].Direction = ParameterDirection.Output;
			array[14].Value = model.ModelSize;
			int num;
			DbHelperSQL.RunProcedure("UP_ZB_TypeInfo_ADD", array, out num, null);
			return int.Parse(array[13].Value.ToString());
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00018E5C File Offset: 0x0001705C
		public bool Update(ZB_TypeInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_TypeInfo set ");
			stringBuilder.Append("TypeName=@TypeName,");
			stringBuilder.Append("TypeCode=@TypeCode,");
			stringBuilder.Append("GroupCode=@GroupCode,");
			stringBuilder.Append("IsPublish=@IsPublish,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("TypePath=@TypePath,");
			stringBuilder.Append("TypeDepth=@TypeDepth,");
			stringBuilder.Append("TypeOrder=@TypeOrder,");
			stringBuilder.Append("TypeDesc=@TypeDesc,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Units=@Units,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("EduStageCode=@EduStageCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("ModelSize=@ModelSize");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsPublish", SqlDbType.Bit, 1),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@TypePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeDepth", SqlDbType.Int, 4),
				new SqlParameter("@TypeOrder", SqlDbType.Int, 4),
				new SqlParameter("@TypeDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Units", SqlDbType.NVarChar, 20),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@ModelSize", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.TypeName;
			array[1].Value = model.TypeCode;
			array[2].Value = model.GroupCode;
			array[3].Value = model.IsPublish;
			array[4].Value = model.ParentID;
			array[5].Value = model.TypePath;
			array[6].Value = model.TypeDepth;
			array[7].Value = model.TypeOrder;
			array[8].Value = model.TypeDesc;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.ColumnId;
			array[11].Value = model.Units;
			array[12].Value = model.Price;
			array[13].Value = model.EduStageCode;
			array[14].Value = model.CreateTime;
			array[15].Value = model.CreateUser;
			array[16].Value = model.Id;
			array[17].Value = model.ModelSize;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001920C File Offset: 0x0001740C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_TypeInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00019268 File Offset: 0x00017468
		public ZB_TypeInfo GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,TypeName,TypeCode,GroupCode,IsPublish,ParentID,TypePath,TypeDepth,TypeOrder,TypeDesc,ColumnPath,ColumnId,Units,Price,EduStageCode,CreateTime,CreateUser,ModelSize from ZB_TypeInfo ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			ZB_TypeInfo zb_TypeInfo = new ZB_TypeInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_TypeInfo result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00019320 File Offset: 0x00017520
		public ZB_TypeInfo DataRowToModel(DataRow row)
		{
			ZB_TypeInfo zb_TypeInfo = new ZB_TypeInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_TypeInfo.Id = int.Parse(row["Id"].ToString());
				}
				if (row["TypeName"] != null)
				{
					zb_TypeInfo.TypeName = row["TypeName"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					zb_TypeInfo.TypeCode = row["TypeCode"].ToString();
				}
				if (row["GroupCode"] != null)
				{
					zb_TypeInfo.GroupCode = row["GroupCode"].ToString();
				}
				if (row["IsPublish"] != null && row["IsPublish"].ToString() != "")
				{
					if (row["IsPublish"].ToString() == "1" || row["IsPublish"].ToString().ToLower() == "true")
					{
						zb_TypeInfo.IsPublish = true;
					}
					else
					{
						zb_TypeInfo.IsPublish = false;
					}
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					zb_TypeInfo.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["TypePath"] != null)
				{
					zb_TypeInfo.TypePath = row["TypePath"].ToString();
				}
				if (row["TypeDepth"] != null && row["TypeDepth"].ToString() != "")
				{
					zb_TypeInfo.TypeDepth = new int?(int.Parse(row["TypeDepth"].ToString()));
				}
				if (row["TypeOrder"] != null && row["TypeOrder"].ToString() != "")
				{
					zb_TypeInfo.TypeOrder = new int?(int.Parse(row["TypeOrder"].ToString()));
				}
				if (row["TypeDesc"] != null)
				{
					zb_TypeInfo.TypeDesc = row["TypeDesc"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					zb_TypeInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_TypeInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Units"] != null)
				{
					zb_TypeInfo.Units = row["Units"].ToString();
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					zb_TypeInfo.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["EduStageCode"] != null)
				{
					zb_TypeInfo.EduStageCode = row["EduStageCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_TypeInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					zb_TypeInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["ModelSize"] != null)
				{
					zb_TypeInfo.ModelSize = row["ModelSize"].ToString();
				}
			}
			return zb_TypeInfo;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000197F8 File Offset: 0x000179F8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,TypeName,TypeCode,GroupCode,IsPublish,ParentID,TypePath,TypeDepth,TypeOrder,TypeDesc,ColumnPath,ColumnId,Units,Price,EduStageCode,CreateTime,CreateUser,ModelSize");
			stringBuilder.Append(" FROM ZB_TypeInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00019860 File Offset: 0x00017A60
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,TypeName,TypeCode,GroupCode,IsPublish,ParentID,TypePath,TypeDepth,TypeOrder,TypeDesc,ColumnPath,ColumnId,Units,Price,EduStageCode,CreateTime,CreateUser,ModelSize ");
			stringBuilder.Append(" FROM ZB_TypeInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001990C File Offset: 0x00017B0C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_TypeInfo ");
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

		// Token: 0x0600016B RID: 363 RVA: 0x00019980 File Offset: 0x00017B80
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
			stringBuilder.Append(")AS Row, T.*  from ZB_TypeInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00019A44 File Offset: 0x00017C44
		public object Movedown(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.RunProcedure("UP_ZB_TypeInfo_movedown", array, null);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00019A8C File Offset: 0x00017C8C
		public object MoveUp(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.RunProcedure("UP_ZB_TypeInfo_moveup", array, null);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00019AD4 File Offset: 0x00017CD4
		public int GetMax(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 Id");
			stringBuilder.Append(" FROM ZB_TypeInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("order by Id desc");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single != null)
			{
				result = int.Parse(single.ToString());
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00019B64 File Offset: 0x00017D64
		public bool Delete(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num;
			DbHelperSQL.RunProcedure("UP_ZB_TypeInfo_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00019BC0 File Offset: 0x00017DC0
		public DataSet GetExportExcelData(string _where)
		{
			string text = "select case a.ParentID WHEN 0 THEN A.TypeName else (select TypeName from ZB_TypeInfo b where b.Id=a.ParentID) end as '一级类型',\r\n            case a.ParentID when 0 then '' else a.TypeName end as '二级类型',\r\n             a.TypeDesc '类型简介',c.DictText '所属分组',\r\n             a.Units '单位',a.Price '单价',d.DictText '学段',a.ModelSize '规格型号' from ZB_TypeInfo a left join Site_Dictionary c on a.GroupCode=c.DictValue and c.DictTypeId=86 \r\n             left join Site_Dictionary d on a.EduStageCode=d.DictValue and d.DictTypeId=39 ";
			if (_where.Trim() != "")
			{
				text = text + " where " + _where;
			}
			text += "  order by TypeOrder";
			return DbHelperSQL.Query(text, null);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00019C14 File Offset: 0x00017E14
		public string GetTypeNameByPath(string columnPath)
		{
			string text = "";
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			for (int i = 0; i < array.Length; i++)
			{
				int id = int.Parse(array[i]);
				ZB_TypeInfo model = this.GetModel(id);
				text = text + model.TypeName + " - ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 2);
			}
			return text;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00019CA8 File Offset: 0x00017EA8
		public string GetTypeNameByPath(int TypeId)
		{
			string result = "";
			ZB_TypeInfo model = this.GetModel(TypeId);
			if (model != null)
			{
				result = this.GetTypeNameByPath(model.TypePath);
			}
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00019CE0 File Offset: 0x00017EE0
		public bool MoveBrand(int columnId, int UporDown, int newColumnId, int isSubItem)
		{
			return UporDown != 3 || newColumnId != 0;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00019D0C File Offset: 0x00017F0C
		public ZB_TypeInfo GetModel(string TypeName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,TypeName,TypeCode,GroupCode,IsPublish,ParentID,TypePath,TypeDepth,TypeOrder,TypeDesc,ColumnPath,ColumnId,Units,Price,EduStageCode,CreateTime,CreateUser,ModelSize from ZB_TypeInfo ");
			stringBuilder.Append(" where TypeName=@TypeName and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = TypeName;
			array[1].Value = ColumnId;
			ZB_TypeInfo zb_TypeInfo = new ZB_TypeInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_TypeInfo result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00019DE0 File Offset: 0x00017FE0
		public DataTable GetGroupNameList(string strWhere)
		{
			DataTable result = new DataTable();
			if (!string.IsNullOrEmpty(strWhere))
			{
				string text = "select a.*,a.TypeName+'('+isnull(b.DictText,'')+')' GroupName from (select * from ZB_TypeInfo where ParentId=0 and " + strWhere + ")a left join Site_Dictionary b on a.GroupCode=b.DictValue and b.DictTypeId=86";
				result = DbHelperSQL.Query(text.ToString(), null).Tables[0];
			}
			return result;
		}
	}
}
