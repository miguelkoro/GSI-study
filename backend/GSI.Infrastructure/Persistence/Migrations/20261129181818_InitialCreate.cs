using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GSI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "blocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_blocks", x => x.Id);
                    table.CheckConstraint("ck_blocks_position_non_negative", "\"Position\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "topics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BlockId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentTopicId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_topics", x => x.Id);
                    table.CheckConstraint("ck_topics_position_non_negative", "\"Position\" >= 0");
                    table.ForeignKey(
                        name: "FK_topics_blocks_BlockId",
                        column: x => x.BlockId,
                        principalTable: "blocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_topics_topics_ParentTopicId",
                        column: x => x.ParentTopicId,
                        principalTable: "topics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    Statement = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Difficulty = table.Column<int>(type: "integer", nullable: false),
                    SourceType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DefaultPoints = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_questions", x => x.Id);
                    table.CheckConstraint("ck_questions_default_points_positive", "\"DefaultPoints\" > 0");
                    table.ForeignKey(
                        name: "FK_questions_topics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "topics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "question_blanks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    Placeholder = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_blanks", x => x.Id);
                    table.CheckConstraint("ck_question_blanks_position_non_negative", "\"Position\" >= 0");
                    table.ForeignKey(
                        name: "FK_question_blanks_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_match_pairs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeftItem = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    RightItem = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_match_pairs", x => x.Id);
                    table.CheckConstraint("ck_question_match_pairs_position_non_negative", "\"Position\" >= 0");
                    table.ForeignKey(
                        name: "FK_question_match_pairs_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_options",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    Explanation = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_options", x => x.Id);
                    table.CheckConstraint("ck_question_options_position_non_negative", "\"Position\" >= 0");
                    table.ForeignKey(
                        name: "FK_question_options_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_ordering_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CorrectPosition = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_ordering_items", x => x.Id);
                    table.CheckConstraint("ck_question_ordering_items_correct_position_non_negative", "\"CorrectPosition\" >= 0");
                    table.ForeignKey(
                        name: "FK_question_ordering_items_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_sources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceType = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Organization = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Year = table.Column<int>(type: "integer", nullable: true),
                    ExamName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Exercise = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    QuestionNumber = table.Column<int>(type: "integer", nullable: true),
                    DocumentReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PageNumber = table.Column<int>(type: "integer", nullable: true),
                    Url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_sources", x => x.Id);
                    table.CheckConstraint("ck_question_sources_page_number_positive", "\"PageNumber\" IS NULL OR \"PageNumber\" > 0");
                    table.CheckConstraint("ck_question_sources_question_number_positive", "\"QuestionNumber\" IS NULL OR \"QuestionNumber\" > 0");
                    table.CheckConstraint("ck_question_sources_year_positive", "\"Year\" IS NULL OR \"Year\" > 0");
                    table.ForeignKey(
                        name: "FK_question_sources_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_true_false",
                columns: table => new
                {
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CorrectAnswer = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_true_false", x => x.QuestionId);
                    table.ForeignKey(
                        name: "FK_question_true_false_questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_blank_accepted_answers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BlankId = table.Column<Guid>(type: "uuid", nullable: false),
                    Answer = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsCaseSensitive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_blank_accepted_answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_question_blank_accepted_answers_question_blanks_BlankId",
                        column: x => x.BlankId,
                        principalTable: "question_blanks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_blocks_Position",
                table: "blocks",
                column: "Position",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_question_blank_accepted_answers_BlankId",
                table: "question_blank_accepted_answers",
                column: "BlankId");

            migrationBuilder.CreateIndex(
                name: "IX_question_blanks_QuestionId_Position",
                table: "question_blanks",
                columns: new[] { "QuestionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_question_match_pairs_QuestionId_Position",
                table: "question_match_pairs",
                columns: new[] { "QuestionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_question_options_QuestionId_Position",
                table: "question_options",
                columns: new[] { "QuestionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_question_ordering_items_QuestionId_CorrectPosition",
                table: "question_ordering_items",
                columns: new[] { "QuestionId", "CorrectPosition" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_question_sources_QuestionId",
                table: "question_sources",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_questions_TopicId",
                table: "questions",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_topics_BlockId_ParentTopicId_Position",
                table: "topics",
                columns: new[] { "BlockId", "ParentTopicId", "Position" },
                unique: true,
                filter: "\"ParentTopicId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_topics_BlockId_Position",
                table: "topics",
                columns: new[] { "BlockId", "Position" },
                unique: true,
                filter: "\"ParentTopicId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_topics_ParentTopicId",
                table: "topics",
                column: "ParentTopicId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "question_blank_accepted_answers");

            migrationBuilder.DropTable(
                name: "question_match_pairs");

            migrationBuilder.DropTable(
                name: "question_options");

            migrationBuilder.DropTable(
                name: "question_ordering_items");

            migrationBuilder.DropTable(
                name: "question_sources");

            migrationBuilder.DropTable(
                name: "question_true_false");

            migrationBuilder.DropTable(
                name: "question_blanks");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "topics");

            migrationBuilder.DropTable(
                name: "blocks");
        }
    }
}
