using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FamilyBudgetMvc.Services
{
  
    public class TransactionData
    {
        [LoadColumn(0)] public string Text { get; set; }
        [LoadColumn(1)] public bool Label { get; set; } 
    }

    
    public class TransactionPrediction : TransactionData
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float Score { get; set; }
    }

    public class BudgetAiService
    {
        private static MLContext _mlContext;
        private static ITransformer _model;
        private static bool _isTrained = false;

        public BudgetAiService()
        {
            _mlContext = new MLContext();
            if (!_isTrained) TrainModel();
        }

        private void TrainModel()
        {
           
            
            var data = new List<TransactionData>
            {
                new TransactionData { Text = "Зарплата прийшла", Label = true },
                new TransactionData { Text = "Купив хліб та молоко", Label = true },
                new TransactionData { Text = "Оплата комуналки", Label = true },
                new TransactionData { Text = "Ліки для бабусі", Label = true },
                new TransactionData { Text = "Книги для навчання", Label = true },
                new TransactionData { Text = "Інвестиція в акції", Label = true },
                new TransactionData { Text = "Казино та ставки", Label = false },
                new TransactionData { Text = "Випивка в барі", Label = false },
                new TransactionData { Text = "Загубив гроші", Label = false },
                new TransactionData { Text = "Купив непотрібну іграшку", Label = false },
                new TransactionData { Text = "Цигарки", Label = false }
            };

            var dataView = _mlContext.Data.LoadFromEnumerable(data);

          
            var pipeline = _mlContext.Transforms.Text.FeaturizeText(outputColumnName: "Features", inputColumnName: nameof(TransactionData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: "Label", featureColumnName: "Features"));

           
            _model = pipeline.Fit(dataView);
            _isTrained = true;
        }

        public string Predict(string description)
        {
            var predictionEngine = _mlContext.Model.CreatePredictionEngine<TransactionData, TransactionPrediction>(_model);
            var result = predictionEngine.Predict(new TransactionData { Text = description });

            return result.Prediction ? " Корисна витрата" : " Можливо, марнотратство";
        }
    }
}