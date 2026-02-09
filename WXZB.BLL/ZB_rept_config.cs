using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000017 RID: 23
	public class ZB_rept_config
	{
		// Token: 0x06000131 RID: 305 RVA: 0x0001627C File Offset: 0x0001447C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_rept_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000162E4 File Offset: 0x000144E4
		public bool Add(ZB_rept_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_rept_config(");
			stringBuilder.Append("Id,StudentAmount,MajorTeacherAmount,ClassAmount,ClassroomAmount,NetworkFacility,MultimediaFacility,SubjectAmount,GradeClassAmount,CEMTeacherAmount,TotalTeacherAmount,ColumnId,ColumnPath,EduStageCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StudentAmount,@MajorTeacherAmount,@ClassAmount,@ClassroomAmount,@NetworkFacility,@MultimediaFacility,@SubjectAmount,@GradeClassAmount,@CEMTeacherAmount,@TotalTeacherAmount,@ColumnId,@ColumnPath,@EduStageCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentAmount", SqlDbType.Int, 4),
				new SqlParameter("@MajorTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@ClassAmount", SqlDbType.Int, 4),
				new SqlParameter("@ClassroomAmount", SqlDbType.Int, 4),
				new SqlParameter("@NetworkFacility", SqlDbType.Int, 4),
				new SqlParameter("@MultimediaFacility", SqlDbType.Int, 4),
				new SqlParameter("@SubjectAmount", SqlDbType.Int, 4),
				new SqlParameter("@GradeClassAmount", SqlDbType.Int, 4),
				new SqlParameter("@CEMTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@TotalTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.StudentAmount;
			array[2].Value = model.MajorTeacherAmount;
			array[3].Value = model.ClassAmount;
			array[4].Value = model.ClassroomAmount;
			array[5].Value = model.NetworkFacility;
			array[6].Value = model.MultimediaFacility;
			array[7].Value = model.SubjectAmount;
			array[8].Value = model.GradeClassAmount;
			array[9].Value = model.CEMTeacherAmount;
			array[10].Value = model.TotalTeacherAmount;
			array[11].Value = model.ColumnId;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.EduStageCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00016558 File Offset: 0x00014758
		public bool Update(ZB_rept_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_rept_config set ");
			stringBuilder.Append("StudentAmount=@StudentAmount,");
			stringBuilder.Append("MajorTeacherAmount=@MajorTeacherAmount,");
			stringBuilder.Append("ClassAmount=@ClassAmount,");
			stringBuilder.Append("ClassroomAmount=@ClassroomAmount,");
			stringBuilder.Append("NetworkFacility=@NetworkFacility,");
			stringBuilder.Append("MultimediaFacility=@MultimediaFacility,");
			stringBuilder.Append("SubjectAmount=@SubjectAmount,");
			stringBuilder.Append("GradeClassAmount=@GradeClassAmount,");
			stringBuilder.Append("CEMTeacherAmount=@CEMTeacherAmount,");
			stringBuilder.Append("TotalTeacherAmount=@TotalTeacherAmount,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("EduStageCode=@EduStageCode");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentAmount", SqlDbType.Int, 4),
				new SqlParameter("@MajorTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@ClassAmount", SqlDbType.Int, 4),
				new SqlParameter("@ClassroomAmount", SqlDbType.Int, 4),
				new SqlParameter("@NetworkFacility", SqlDbType.Int, 4),
				new SqlParameter("@MultimediaFacility", SqlDbType.Int, 4),
				new SqlParameter("@SubjectAmount", SqlDbType.Int, 4),
				new SqlParameter("@GradeClassAmount", SqlDbType.Int, 4),
				new SqlParameter("@CEMTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@TotalTeacherAmount", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StudentAmount;
			array[1].Value = model.MajorTeacherAmount;
			array[2].Value = model.ClassAmount;
			array[3].Value = model.ClassroomAmount;
			array[4].Value = model.NetworkFacility;
			array[5].Value = model.MultimediaFacility;
			array[6].Value = model.SubjectAmount;
			array[7].Value = model.GradeClassAmount;
			array[8].Value = model.CEMTeacherAmount;
			array[9].Value = model.TotalTeacherAmount;
			array[10].Value = model.ColumnId;
			array[11].Value = model.ColumnPath;
			array[12].Value = model.EduStageCode;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00016850 File Offset: 0x00014A50
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_rept_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000168D0 File Offset: 0x00014AD0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_rept_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001692C File Offset: 0x00014B2C
		public ZB_rept_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentAmount,MajorTeacherAmount,ClassAmount,ClassroomAmount,NetworkFacility,MultimediaFacility,SubjectAmount,GradeClassAmount,CEMTeacherAmount,TotalTeacherAmount,ColumnId,ColumnPath,EduStageCode from ZB_rept_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_rept_config zb_rept_config = new ZB_rept_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_rept_config result;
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

		// Token: 0x06000137 RID: 311 RVA: 0x000169E4 File Offset: 0x00014BE4
		public ZB_rept_config DataRowToModel(DataRow row)
		{
			ZB_rept_config zb_rept_config = new ZB_rept_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_rept_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["StudentAmount"] != null && row["StudentAmount"].ToString() != "")
				{
					zb_rept_config.StudentAmount = new int?(int.Parse(row["StudentAmount"].ToString()));
				}
				if (row["MajorTeacherAmount"] != null && row["MajorTeacherAmount"].ToString() != "")
				{
					zb_rept_config.MajorTeacherAmount = new int?(int.Parse(row["MajorTeacherAmount"].ToString()));
				}
				if (row["ClassAmount"] != null && row["ClassAmount"].ToString() != "")
				{
					zb_rept_config.ClassAmount = new int?(int.Parse(row["ClassAmount"].ToString()));
				}
				if (row["ClassroomAmount"] != null && row["ClassroomAmount"].ToString() != "")
				{
					zb_rept_config.ClassroomAmount = new int?(int.Parse(row["ClassroomAmount"].ToString()));
				}
				if (row["NetworkFacility"] != null && row["NetworkFacility"].ToString() != "")
				{
					zb_rept_config.NetworkFacility = new int?(int.Parse(row["NetworkFacility"].ToString()));
				}
				if (row["MultimediaFacility"] != null && row["MultimediaFacility"].ToString() != "")
				{
					zb_rept_config.MultimediaFacility = new int?(int.Parse(row["MultimediaFacility"].ToString()));
				}
				if (row["SubjectAmount"] != null && row["SubjectAmount"].ToString() != "")
				{
					zb_rept_config.SubjectAmount = new int?(int.Parse(row["SubjectAmount"].ToString()));
				}
				if (row["GradeClassAmount"] != null && row["GradeClassAmount"].ToString() != "")
				{
					zb_rept_config.GradeClassAmount = new int?(int.Parse(row["GradeClassAmount"].ToString()));
				}
				if (row["CEMTeacherAmount"] != null && row["CEMTeacherAmount"].ToString() != "")
				{
					zb_rept_config.CEMTeacherAmount = new int?(int.Parse(row["CEMTeacherAmount"].ToString()));
				}
				if (row["TotalTeacherAmount"] != null && row["TotalTeacherAmount"].ToString() != "")
				{
					zb_rept_config.TotalTeacherAmount = new int?(int.Parse(row["TotalTeacherAmount"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_rept_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_rept_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["EduStageCode"] != null)
				{
					zb_rept_config.EduStageCode = row["EduStageCode"].ToString();
				}
			}
			return zb_rept_config;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00016E58 File Offset: 0x00015058
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StudentAmount,MajorTeacherAmount,ClassAmount,ClassroomAmount,NetworkFacility,MultimediaFacility,SubjectAmount,GradeClassAmount,CEMTeacherAmount,TotalTeacherAmount,ColumnId,ColumnPath,EduStageCode ");
			stringBuilder.Append(" FROM ZB_rept_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00016EC0 File Offset: 0x000150C0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StudentAmount,MajorTeacherAmount,ClassAmount,ClassroomAmount,NetworkFacility,MultimediaFacility,SubjectAmount,GradeClassAmount,CEMTeacherAmount,TotalTeacherAmount,ColumnId,ColumnPath,EduStageCode ");
			stringBuilder.Append(" FROM ZB_rept_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00016F6C File Offset: 0x0001516C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_rept_config ");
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

		// Token: 0x0600013B RID: 315 RVA: 0x00016FE0 File Offset: 0x000151E0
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
			stringBuilder.Append(")AS Row, T.*  from ZB_rept_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000170A4 File Offset: 0x000152A4
		public ZB_rept_config GetModel(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentAmount,MajorTeacherAmount,ClassAmount,ClassroomAmount,NetworkFacility,MultimediaFacility,SubjectAmount,GradeClassAmount,CEMTeacherAmount,TotalTeacherAmount,ColumnId,ColumnPath,EduStageCode from ZB_rept_config ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			ZB_rept_config zb_rept_config = new ZB_rept_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_rept_config result;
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

		// Token: 0x0600013D RID: 317 RVA: 0x0001715C File Offset: 0x0001535C
		public bool Exists(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_rept_config");
			stringBuilder.Append(" where ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
