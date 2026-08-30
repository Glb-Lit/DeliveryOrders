using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Delivery.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInsertOrderFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE FUNCTION insert_order(
                    p_sender_city text,
                    p_sender_address text,
                    p_receiver_city text,
                    p_receiver_address text,
                    p_weight numeric,
                    p_pickup_date date,
                    OUT out_id uuid,
                    OUT out_created_at timestamptz,
                    OUT out_order_number text
                )
                RETURNS record
                LANGUAGE plpgsql
                AS $$
                DECLARE
                    v_seq bigint;
                BEGIN
                    v_seq := nextval('order_number_seq');
                    out_order_number := 'ORD-' || v_seq::text;

                    INSERT INTO ""Orders"" (
                        ""Id"",
                        ""OrderNumber"",
                        ""SenderCity"",
                        ""SenderAddress"",
                        ""ReceiverCity"",
                        ""ReceiverAddress"",
                        ""Weight"",
                        ""PickupDate"",
                        ""CreatedAt""
                    )
                    VALUES (
                        gen_random_uuid(),
                        out_order_number,
                        p_sender_city,
                        p_sender_address,
                        p_receiver_city,
                        p_receiver_address,
                        p_weight,
                        p_pickup_date,
                        CURRENT_TIMESTAMP
                    )
                    RETURNING ""Id"", ""CreatedAt"" INTO out_id, out_created_at;
                END;
                $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS insert_order(text, text, text, text, numeric, date);");
        }
    }
}
