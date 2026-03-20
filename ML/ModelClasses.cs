using Microsoft.ML.Data;

namespace MyProject.ML;

public class ModelInput
{
  [ColumnName(@"rate_code")]
  public float RateCode { get; set; } = 1;

  [ColumnName(@"passenger_count")]
  public float PassengerCount { get; set; } = 1;

  [ColumnName(@"trip_distance")]
  public float TripDistance { get; set; } = 1.0f;

  [ColumnName(@"payment_type")]
  public string PaymentType { get; set; } = "CRD";

  [ColumnName(@"fare_amount")]
  public float FareAmount { get; set; }

}

/// <summary>
/// model output class for MLModel.
/// </summary>
public class ModelOutput
{
  [ColumnName(@"Score")]
  public float Score { get; set; }
}