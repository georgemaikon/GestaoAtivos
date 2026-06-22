using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoAtivos.Infraestrutura.Migrations
{
    /// <summary>
    /// Migration de dados de exemplo (não é aplicada automaticamente como parte da criação do schema).
    /// Popula a base com ativos reais da B3, operações de compra/venda, posições consolidadas e
    /// dividendos, para permitir testar a aplicação com dados realistas.
    /// Para deixar de fora dos dados de exemplo, simplesmente não aplique esta migration
    /// (ex.: rode "dotnet ef database update Inicial" para parar antes dela).
    /// </summary>
    public partial class SeedDadosExemploB3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tipos de ativo
            migrationBuilder.Sql(@"
INSERT INTO tipos_ativo (id, nome, descricao, criado_em, atualizado_em) VALUES
('3a752ce4-b25a-4097-9c28-da412a7235f2', 'Ação', 'Ações ordinárias e preferenciais negociadas na B3', '2025-01-02 12:00:00+00', NULL),
('10e1b1bc-9636-46c3-908c-3dcea2105020', 'Fundo Imobiliário', 'Fundos de investimento imobiliário (FIIs) negociados na B3', '2025-01-02 12:00:00+00', NULL);
");

            // Ativos (tickers reais negociados na B3)
            migrationBuilder.Sql(@"
INSERT INTO ativos (id, ticker, nome, tipo_ativo_id, setor, segmento, criado_em, atualizado_em) VALUES
('920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 'PETR4', 'Petróleo Brasileiro S.A. - Petrobras', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Petróleo, Gás e Biocombustíveis', 'Exploração, Refino e Distribuição', '2025-01-02 12:00:00+00', NULL),
('b91a3184-fa99-40d8-9ddc-e165f2050597', 'VALE3', 'Vale S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Materiais Básicos', 'Mineração', '2025-01-02 12:00:00+00', NULL),
('a0b08350-d686-4dcc-a0cf-81e9b129e6f8', 'BBAS3', 'Banco do Brasil S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Financeiro', 'Bancos', '2025-01-02 12:00:00+00', NULL),
('86bf3d85-dfc6-418c-9a98-e6db7d550daf', 'ITSA3', 'Itaúsa S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Financeiro', 'Holdings Diversificadas', '2025-01-02 12:00:00+00', NULL),
('cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 'CPLE3', 'Companhia Paranaense de Energia - Copel', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Utilidade Pública', 'Energia Elétrica', '2025-01-02 12:00:00+00', NULL),
('aab2b9a7-8029-4218-a568-4751737f233c', 'ITUB4', 'Itaú Unibanco Holding S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Financeiro', 'Bancos', '2025-01-02 12:00:00+00', NULL),
('953729b9-622f-4e2e-b453-02d5dcb23cec', 'BBDC4', 'Banco Bradesco S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Financeiro', 'Bancos', '2025-01-02 12:00:00+00', NULL),
('e779d80b-6bcd-4b80-901f-f165ef8fa81c', 'ABEV3', 'Ambev S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Consumo não Cíclico', 'Bebidas', '2025-01-02 12:00:00+00', NULL),
('557aa5fc-220d-4fcb-a5c2-5cbeae909d29', 'WEGE3', 'WEG S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Bens Industriais', 'Máquinas e Equipamentos', '2025-01-02 12:00:00+00', NULL),
('04ba2f03-830c-40dd-9f22-af6f26910133', 'MGLU3', 'Magazine Luiza S.A.', '3a752ce4-b25a-4097-9c28-da412a7235f2', 'Consumo Cíclico', 'Varejo', '2025-01-02 12:00:00+00', NULL),
('4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 'MXRF11', 'Maxi Renda Fundo de Investimento Imobiliário', '10e1b1bc-9636-46c3-908c-3dcea2105020', 'Fundos Imobiliários', 'Papéis e Recebíveis', '2025-01-02 12:00:00+00', NULL),
('e1f99d4a-47f7-49f1-b3dc-ab51443493e2', 'HGLG11', 'CSHG Logística Fundo de Investimento Imobiliário', '10e1b1bc-9636-46c3-908c-3dcea2105020', 'Fundos Imobiliários', 'Galpões Logísticos', '2025-01-02 12:00:00+00', NULL);
");

            // Operações de compra e venda
            migrationBuilder.Sql(@"
INSERT INTO operacoes (id, ativo_id, tipo_operacao, data, quantidade, preco_unitario, custo_medio_na_venda, criado_em, atualizado_em) VALUES
('e9bd2aa4-9baa-420a-be3c-da0d431a95ec', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 1, '2025-03-10', 200, 32.40, NULL, '2025-03-10 12:00:00+00', NULL),
('dd7caffe-f1c3-4c46-82a3-9871f97c46dc', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 1, '2025-08-05', 100, 35.80, NULL, '2025-08-05 12:00:00+00', NULL),
('a2cd22c2-f0e1-4382-a2c0-3fcd2ecf5669', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 2, '2026-02-12', 50, 41.20, 33.533333, '2026-02-12 12:00:00+00', NULL),

('5e410660-2097-4ffd-8903-4430a12ebd5e', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 1, '2025-01-15', 80, 68.90, NULL, '2025-01-15 12:00:00+00', NULL),
('04d391a3-9de3-4519-8ee7-7adaca57aac0', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 1, '2025-09-20', 40, 75.30, NULL, '2025-09-20 12:00:00+00', NULL),

('36e6278d-6217-4cec-8760-0fd1bd40c5e5', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8', 1, '2025-02-01', 300, 26.50, NULL, '2025-02-01 12:00:00+00', NULL),
('ade6a27f-2063-4c9b-8325-28534f088798', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8', 1, '2025-11-10', 200, 22.10, NULL, '2025-11-10 12:00:00+00', NULL),

('0a88ddaf-6175-43de-913a-9212b9064f9e', '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 1, '2025-04-22', 500, 10.20, NULL, '2025-04-22 12:00:00+00', NULL),
('c2007962-cceb-41f2-bf5a-e33a32388ac2', '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 1, '2026-01-08', 300, 12.40, NULL, '2026-01-08 12:00:00+00', NULL),

('30e0c31f-3a4a-4412-8425-dae3366f96a1', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 1, '2025-05-30', 400, 11.85, NULL, '2025-05-30 12:00:00+00', NULL),
('b96dc5ea-c22c-4230-81ec-3ade7332c138', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 1, '2025-12-15', 200, 13.95, NULL, '2025-12-15 12:00:00+00', NULL),

('f62f1cfb-6ad9-4c84-8b1a-2fdf073d3929', 'aab2b9a7-8029-4218-a568-4751737f233c', 1, '2025-03-03', 150, 32.60, NULL, '2025-03-03 12:00:00+00', NULL),
('dc80fcd8-0c78-471d-857a-f3cb3896660f', 'aab2b9a7-8029-4218-a568-4751737f233c', 1, '2025-10-18', 100, 36.90, NULL, '2025-10-18 12:00:00+00', NULL),
('c675cc01-792e-4c1e-9680-95897f362946', 'aab2b9a7-8029-4218-a568-4751737f233c', 2, '2026-04-02', 50, 40.10, 34.32, '2026-04-02 12:00:00+00', NULL),

('3020dc7d-c442-4d05-8ddd-b011ae540cce', '953729b9-622f-4e2e-b453-02d5dcb23cec', 1, '2025-02-20', 400, 14.30, NULL, '2025-02-20 12:00:00+00', NULL),
('1b378632-4179-4d5c-8357-e47c593af604', '953729b9-622f-4e2e-b453-02d5dcb23cec', 1, '2025-09-05', 300, 16.10, NULL, '2025-09-05 12:00:00+00', NULL),

('e9f80061-fda8-4316-b8f3-51491cd9daa4', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', 1, '2025-01-25', 600, 13.40, NULL, '2025-01-25 12:00:00+00', NULL),
('87acb0e2-cd3d-4488-8551-8df14c750c86', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', 1, '2025-07-14', 400, 14.90, NULL, '2025-07-14 12:00:00+00', NULL),

('e3165551-5515-4c89-89a4-9e5bb419b0c0', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29', 1, '2025-04-09', 100, 38.20, NULL, '2025-04-09 12:00:00+00', NULL),
('982b937d-3add-46cf-90f3-d91b44463824', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29', 1, '2026-02-25', 50, 41.60, NULL, '2026-02-25 12:00:00+00', NULL),

('e0572e69-813e-4591-9aa9-df3e87342eac', '04ba2f03-830c-40dd-9f22-af6f26910133', 1, '2025-01-10', 2000, 9.80, NULL, '2025-01-10 12:00:00+00', NULL),
('e577a6e2-6cfa-45fe-adc2-2854d57b843b', '04ba2f03-830c-40dd-9f22-af6f26910133', 1, '2025-06-22', 1000, 8.10, NULL, '2025-06-22 12:00:00+00', NULL),
('4f640d3d-eed4-4fb7-b01f-4412b9162d18', '04ba2f03-830c-40dd-9f22-af6f26910133', 2, '2026-03-15', 500, 7.40, 9.233333, '2026-03-15 12:00:00+00', NULL),

('0b244e5b-50c6-4d95-8913-16a626256ab8', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 1, '2025-02-12', 1000, 9.55, NULL, '2025-02-12 12:00:00+00', NULL),
('93d15f2e-b291-413a-b1e1-47d75cf13fe4', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 1, '2025-08-19', 500, 9.75, NULL, '2025-08-19 12:00:00+00', NULL),

('4d4b791a-b22a-492b-a4de-ae85d54f06f8', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', 1, '2025-03-18', 40, 142.30, NULL, '2025-03-18 12:00:00+00', NULL),
('265d0447-0a9b-49a5-9870-82977c607bbb', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', 1, '2025-12-02', 20, 148.90, NULL, '2025-12-02 12:00:00+00', NULL);
");

            // Posições consolidadas por ativo (refletem o resultado das operações acima)
            migrationBuilder.Sql(@"
INSERT INTO posicoes_ativo (id, ativo_id, quantidade_total, custo_medio, criado_em, atualizado_em) VALUES
('47c36ba6-fc93-4501-a57c-a00cec88af82', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 250, 33.533333, '2025-03-10 12:00:00+00', '2026-02-12 12:00:00+00'),
('c851126f-3df4-46d3-bba4-13735fdd7016', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 120, 71.033333, '2025-01-15 12:00:00+00', '2025-09-20 12:00:00+00'),
('c04ca9f7-7b8a-43de-b24c-7cb260107733', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8', 500, 24.74, '2025-02-01 12:00:00+00', '2025-11-10 12:00:00+00'),
('e764f65f-43ae-4496-a5a0-cf40b273ee70', '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 800, 11.025, '2025-04-22 12:00:00+00', '2026-01-08 12:00:00+00'),
('dfa16822-28d5-4990-919f-1d81a6664466', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 600, 12.55, '2025-05-30 12:00:00+00', '2025-12-15 12:00:00+00'),
('c02446f2-d48d-4c42-a1ae-e8915870fac3', 'aab2b9a7-8029-4218-a568-4751737f233c', 200, 34.32, '2025-03-03 12:00:00+00', '2026-04-02 12:00:00+00'),
('4ad15f4d-2657-4b02-bb08-3ca81757ce75', '953729b9-622f-4e2e-b453-02d5dcb23cec', 700, 15.071429, '2025-02-20 12:00:00+00', '2025-09-05 12:00:00+00'),
('cb048c73-add6-4b92-9941-620f5bb006c2', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', 1000, 14.00, '2025-01-25 12:00:00+00', '2025-07-14 12:00:00+00'),
('a3e99322-b926-4232-aed2-ce9f543bbd63', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29', 150, 39.333333, '2025-04-09 12:00:00+00', '2026-02-25 12:00:00+00'),
('8ac73d1e-c239-4755-b74e-b5e3cf6b9e6b', '04ba2f03-830c-40dd-9f22-af6f26910133', 2500, 9.233333, '2025-01-10 12:00:00+00', '2026-03-15 12:00:00+00'),
('49390480-7326-407a-a953-dc8999c94d0c', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 1500, 9.616667, '2025-02-12 12:00:00+00', '2025-08-19 12:00:00+00'),
('1a9ad6bc-2aa9-4269-8160-03d797a6a2f9', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', 60, 144.50, '2025-03-18 12:00:00+00', '2025-12-02 12:00:00+00');
");

            // Dividendos / JCP / rendimentos
            migrationBuilder.Sql(@"
INSERT INTO dividendos (id, ativo_id, data_ex, data_pagamento, tipo_provento, valor_por_cota, quantidade_na_data, criado_em, atualizado_em) VALUES
('81e36f60-6c4e-49c5-8ce5-f275ef05b699', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', '2025-05-20', '2025-06-13', 2, 1.20, 200, '2025-05-20 12:00:00+00', NULL),
('46d70221-16b5-4eca-90ca-02d967474002', '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', '2025-11-25', '2025-12-18', 1, 1.45, 300, '2025-11-25 12:00:00+00', NULL),

('9b41443c-cb2f-4da3-8141-e885ba634e10', 'b91a3184-fa99-40d8-9ddc-e165f2050597', '2025-04-10', '2025-04-30', 1, 2.10, 80, '2025-04-10 12:00:00+00', NULL),
('d936465f-bfcc-4790-8372-3332fe3c2bd3', 'b91a3184-fa99-40d8-9ddc-e165f2050597', '2025-10-28', '2025-11-18', 1, 1.95, 120, '2025-10-28 12:00:00+00', NULL),

('e6701beb-e5c6-42f5-b32b-0980ab42a84e', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8', '2025-06-12', '2025-07-02', 2, 0.85, 300, '2025-06-12 12:00:00+00', NULL),
('8619f1a3-fb0d-4548-b052-407f4f5600b5', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8', '2025-12-20', '2026-01-09', 2, 0.78, 500, '2025-12-20 12:00:00+00', NULL),

('d81067a4-3879-481f-8eaf-55cd694bd0a7', '86bf3d85-dfc6-418c-9a98-e6db7d550daf', '2025-08-14', '2025-09-03', 2, 0.32, 500, '2025-08-14 12:00:00+00', NULL),
('c2208dc6-be79-4168-97a9-584dd42d14d1', '86bf3d85-dfc6-418c-9a98-e6db7d550daf', '2026-03-10', '2026-03-30', 2, 0.30, 800, '2026-03-10 12:00:00+00', NULL),

('69324d9b-4fb7-4af4-a9c8-0e60694290f2', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', '2025-09-18', '2025-10-08', 1, 0.55, 400, '2025-09-18 12:00:00+00', NULL),
('dd3db592-785e-4652-8002-e70ead0e44df', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', '2026-02-05', '2026-02-25', 1, 0.48, 600, '2026-02-05 12:00:00+00', NULL),

('b1ba4f44-6951-4a35-b69a-172fc62773a4', 'aab2b9a7-8029-4218-a568-4751737f233c', '2025-05-22', '2025-06-11', 2, 0.95, 150, '2025-05-22 12:00:00+00', NULL),
('27fd1cfe-2163-4d58-874c-2fab545f8bbe', 'aab2b9a7-8029-4218-a568-4751737f233c', '2025-12-10', '2025-12-30', 1, 1.05, 250, '2025-12-10 12:00:00+00', NULL),

('c041e28e-1e43-4645-abf7-0d428978853c', '953729b9-622f-4e2e-b453-02d5dcb23cec', '2025-06-30', '2025-07-21', 2, 0.40, 400, '2025-06-30 12:00:00+00', NULL),
('a4f57df5-a9d1-47c1-8995-87f9780b1a80', '953729b9-622f-4e2e-b453-02d5dcb23cec', '2025-11-20', '2025-12-10', 2, 0.38, 700, '2025-11-20 12:00:00+00', NULL),

('dc5af206-bf8c-4c5b-a960-63cecf7a49c2', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '2025-04-15', '2025-05-05', 1, 0.22, 600, '2025-04-15 12:00:00+00', NULL),
('a5fc2ad5-6510-4401-8aba-3f877865b1c5', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '2025-10-08', '2025-10-28', 1, 0.25, 1000, '2025-10-08 12:00:00+00', NULL),

('ee40ec0a-c768-45dd-b8ca-25f51ad79b73', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29', '2025-08-20', '2025-09-09', 1, 0.18, 100, '2025-08-20 12:00:00+00', NULL),
('594c7f22-8ba6-4da3-8b07-ab36327e178f', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29', '2026-04-15', '2026-05-05', 1, 0.20, 150, '2026-04-15 12:00:00+00', NULL),

('4f87dd0c-f94b-4482-b954-c81ad4f27d90', '04ba2f03-830c-40dd-9f22-af6f26910133', '2025-04-01', '2025-04-21', 1, 0.05, 2000, '2025-04-01 12:00:00+00', NULL),

('a209a517-a381-45f0-ae6d-9578201b15ce', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', '2025-04-30', '2025-05-14', 3, 0.095, 1000, '2025-04-30 12:00:00+00', NULL),
('47c37b65-324a-4da4-86ea-b706a2124478', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', '2025-09-30', '2025-10-14', 3, 0.098, 1500, '2025-09-30 12:00:00+00', NULL),
('50c068e3-7d41-494c-81a9-8b003e742ced', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', '2026-05-29', '2026-06-13', 3, 0.10, 1500, '2026-05-29 12:00:00+00', NULL),

('8f76dade-de0e-4d3a-823f-37c6f9050803', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', '2025-05-30', '2025-06-13', 3, 1.05, 40, '2025-05-30 12:00:00+00', NULL),
('fbf9fa21-b67d-4927-bc92-7fe51d757db3', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', '2025-12-30', '2026-01-14', 3, 1.08, 60, '2025-12-30 12:00:00+00', NULL),
('4e46ee8e-2e63-44d1-80da-19f2e3d4b9bf', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2', '2026-05-29', '2026-06-13', 3, 1.10, 60, '2026-05-29 12:00:00+00', NULL);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM dividendos WHERE ativo_id IN (
    '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8',
    '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 'aab2b9a7-8029-4218-a568-4751737f233c',
    '953729b9-622f-4e2e-b453-02d5dcb23cec', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29',
    '04ba2f03-830c-40dd-9f22-af6f26910133', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2'
);

DELETE FROM operacoes WHERE ativo_id IN (
    '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8',
    '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 'aab2b9a7-8029-4218-a568-4751737f233c',
    '953729b9-622f-4e2e-b453-02d5dcb23cec', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29',
    '04ba2f03-830c-40dd-9f22-af6f26910133', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2'
);

DELETE FROM posicoes_ativo WHERE ativo_id IN (
    '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8',
    '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 'aab2b9a7-8029-4218-a568-4751737f233c',
    '953729b9-622f-4e2e-b453-02d5dcb23cec', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29',
    '04ba2f03-830c-40dd-9f22-af6f26910133', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2'
);

DELETE FROM ativos WHERE id IN (
    '920a4472-83a5-4ad3-ba06-7f0b7f0ae317', 'b91a3184-fa99-40d8-9ddc-e165f2050597', 'a0b08350-d686-4dcc-a0cf-81e9b129e6f8',
    '86bf3d85-dfc6-418c-9a98-e6db7d550daf', 'cbb8bcab-ffd4-4cb5-a726-bdcb24b95abc', 'aab2b9a7-8029-4218-a568-4751737f233c',
    '953729b9-622f-4e2e-b453-02d5dcb23cec', 'e779d80b-6bcd-4b80-901f-f165ef8fa81c', '557aa5fc-220d-4fcb-a5c2-5cbeae909d29',
    '04ba2f03-830c-40dd-9f22-af6f26910133', '4a4c5d04-d9cd-4a73-a6b7-3d9b45b9e0c8', 'e1f99d4a-47f7-49f1-b3dc-ab51443493e2'
);

DELETE FROM tipos_ativo WHERE id IN ('3a752ce4-b25a-4097-9c28-da412a7235f2', '10e1b1bc-9636-46c3-908c-3dcea2105020');
");
        }
    }
}
