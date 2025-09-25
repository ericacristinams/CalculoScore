resource "aws_dynamodb_table" "score_calculations" {
  name         = "ScoreCalculations"
  billing_mode = "PAY_PER_REQUEST"
  hash_key     = "CalculationId"

  attribute { name = "CalculationId" type = "S" }
  attribute { name = "ClientId"      type = "S" }
  attribute { name = "CreatedAt"     type = "S" }

  global_secondary_index {
    name            = "GSI1"
    hash_key        = "ClientId"
    range_key       = "CreatedAt"
    projection_type = "ALL"
  }
}

resource "aws_dynamodb_table" "score_rules" {
  name         = "ScoreRules"
  billing_mode = "PAY_PER_REQUEST"
  hash_key     = "Key"

  attribute { name = "Key" type = "S" }
}