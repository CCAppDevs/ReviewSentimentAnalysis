using DataProcessing;
using ICSharpCode.SharpZipLib.Tar;
using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProcessing
{
    public class ReviewSentiment
    {
        protected MLContext _ctx { get; set; }
        private string _dataPath { get; set; }
        private bool _hasHeader { get; set; }
        private IDataView _trainingData { get; set; }
        private IEstimator<ITransformer> _pipeline { get; set; }
        private ITransformer _trainedModel { get; set; }
        private PredictionEngine<ReviewInput, ReviewOutput> _predictionEngine { get; set; }

        public ReviewSentiment(string dataPath, bool hasHeader)
        {
            //Step 1. Create an ML Context
            _ctx = new MLContext();

            //Step 2. Load Data from File
            _dataPath = dataPath;
            _hasHeader = hasHeader;
            _trainingData = LoadData(dataPath, hasHeader);

            //Step 3. Build your data processing and training pipeline
            _pipeline = BuildPipeline();

            //Step 4. Train your model
            _trainedModel = TrainModel(_trainingData);

            //Step 5. Make predictions using your trained model
            _predictionEngine = GetPredictionEngine(_trainedModel);
        }

        private PredictionEngine<ReviewInput, ReviewOutput> GetPredictionEngine(ITransformer trainedModel)
        {
            return _ctx.Model
                .CreatePredictionEngine<ReviewInput, ReviewOutput>(trainedModel);
        }

        private IEstimator<ITransformer> BuildPipeline()
        {
            return _ctx.Transforms.Text
                .FeaturizeText("Features", nameof(ReviewInput.Review))
                .Append(_ctx.BinaryClassification.Trainers
                    .LbfgsLogisticRegression("Label", "Features"));
        }

        public IDataView LoadData(string dataPath, bool hasHeader)
        {
            //Step 2. Read in the input data from a text file for model training
            _dataPath = dataPath;
            _hasHeader = hasHeader;

            return _trainingData = _ctx.Data
                .LoadFromTextFile<ReviewInput>(_dataPath, hasHeader: _hasHeader);
        }

        public ITransformer TrainModel(IDataView trainingData)
        {
            return _pipeline.Fit(trainingData);
        }

        public ReviewOutput Predict(ReviewInput input)
        {
            return _predictionEngine.Predict(input);
        }
    }
}
