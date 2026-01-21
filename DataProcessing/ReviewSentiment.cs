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
    public class ReviewSentiment<T, K>
        where T : class
        where K : class, new()
    {
        protected MLContext _ctx { get; set; }
        private string _dataPath { get; set; }
        private bool _hasHeader { get; set; }
        private IDataView _trainingData { get; set; }
        private IEstimator<ITransformer> _pipeline { get; set; }
        private ITransformer _trainedModel { get; set; }
        private PredictionEngine<T, K> _predictionEngine { get; set; }

        public ReviewSentiment(string dataPath, bool hasHeader, string sourceColumn)
        {
            //Step 1. Create an ML Context
            _ctx = new MLContext();

            //Step 2. Load Data from File
            _dataPath = dataPath;
            _hasHeader = hasHeader;
            _trainingData = LoadData(dataPath, hasHeader);

            //Step 3. Build your data processing and training pipeline
            _pipeline = BuildPipeline(sourceColumn);

            //Step 4. Train your model
            _trainedModel = TrainModel(_trainingData);

            //Step 5. Make predictions using your trained model
            _predictionEngine = GetPredictionEngine(_trainedModel);
        }

        private PredictionEngine<T, K> GetPredictionEngine(ITransformer trainedModel)
        {
            return _ctx.Model
                .CreatePredictionEngine<T, K>(trainedModel);
        }

        private IEstimator<ITransformer> BuildPipeline(string source)
        {
            return _ctx.Transforms.Text
                .FeaturizeText("Features", source)
                .Append(_ctx.BinaryClassification.Trainers
                    .LbfgsLogisticRegression("Label", "Features"));
        }

        public IDataView LoadData(string dataPath, bool hasHeader)
        {
            //Step 2. Read in the input data from a text file for model training
            _dataPath = dataPath;
            _hasHeader = hasHeader;

            return _trainingData = _ctx.Data
                .LoadFromTextFile<T>(_dataPath, hasHeader: _hasHeader);
        }

        public ITransformer TrainModel(IDataView trainingData)
        {
            return _pipeline.Fit(trainingData);
        }

        public K Predict(T input)
        {
            return _predictionEngine.Predict(input);
        }
    }
}
