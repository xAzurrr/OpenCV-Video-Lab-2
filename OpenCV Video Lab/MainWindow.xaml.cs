using Microsoft.Win32;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace OpenCV_Video_Lab
{
    public partial class MainWindow : System.Windows.Window
    {
        private VideoCapture capture; 
        private bool playing     = false;
        private bool isGrayScale = false;
        private bool isCanny     = false;

        private async Task LoopVideo() // async Task = this method can run simultaneously with other tasks
        {
            while (playing)
            {

                if (!capture.IsOpened()) // check if the video file is opened
                {
                    return; // if the vide file is not open, exit the loop
                }

                using (var frame = new Mat()) // Mat is a class from opencv that represents a imange or a frame in a video and is used to store the video frames 
                {

                    if(!capture.Read(frame)) // looks for the next frame in the video file and reads it into the frame variable
                    {
                        capture.Set(VideoCaptureProperties.PosFrames, 0); // sets the video frame position to the beginning of the video 
                        continue; // continue is used to skip the rest of the loop
                    }

                    Mat displayFrame = frame; // erstellt eine neue Mat Variabele die das aktuelle bild speicher (frame)
                    if (isGrayScale)
                    {
                        displayFrame = new Mat(); // erstellt eine neue Variabele die das aktuelle bild saved 
                        Cv2.CvtColor(frame, displayFrame, ColorConversionCodes.BGR2GRAY); // converts the frame to grayscale if isGrayScale is true
                        Cv2.CvtColor(displayFrame, displayFrame, ColorConversionCodes.GRAY2BGR); // converts the grayscale frame back to BGR for display
                    }
                    else if (isCanny)
                    {
                        displayFrame = new Mat();
                        Cv2.CvtColor(frame, displayFrame, ColorConversionCodes.BGR2GRAY); // canny edge bruacht graustuffen modus sonst gehts nicht 
                        Cv2.Canny(displayFrame, displayFrame, 50, 100); // fügt canny edge detection hinzu, die werte 100 und 200 sind die thresholds für die edge detection 100 und 200 sind herkömliche werte, ich nutze aber 50,100 da es besser funkt
                        Cv2.CvtColor(displayFrame, displayFrame, ColorConversionCodes.GRAY2BGR); // converts the grayscale frame back to BGR for display
                    }

                    BitmapSource bitmap = displayFrame.ToBitmapSource(); // converts the frame to a Bitmapsource, which is used in wpf for images
                    bitmap.Freeze(); // WPF requires that the BitmapSource is frozen before wpf can use it, this is for performance reasons, <WITCHTIG> nochmal nachschauen <LÖSCHEN SPÄTER> 
                    VideoImage.Source = bitmap; // sets the videoimage source to bitmap, so the image can be displayed in the wpf.xaml window or the programmfs

                }

                await Task.Delay(16); // wartet 16 milisek bevor der nächste frame geladen wird, herkömliche werte sind 30ms für 30fps, 40ms für 25fps, 50ms für 20fps, etc.
            }
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void btnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // Creates a new OpenFileDialog instance for selectig a video file 
            openFileDialog.Filter = "Video Files|*.mp4;*.avi;*.mov;*.mkv"; // Sets the filter for video files so only these data types show up in the selection dialog

            // setzt die initail directory für den file dialog, zum order wo mein beispiel video liegt, hier kann man auch gut seine videos speichern
            string projectFolder = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            string videoFolder = System.IO.Path.Combine(projectFolder, "OpenCV Video Lab Videos Folder");
            openFileDialog.InitialDirectory = videoFolder;

            if (openFileDialog.ShowDialog() == true)
            {
                capture = new VideoCapture(openFileDialog.FileName); // here we create a new video capture object with the selected file name from the openfiledialog
                playing = true; // sets the bool playing to true so the video is playing immediately after selecting a file
                await LoopVideo();
            }
        }

        private void btnConvertVideoToGray_Click(object sender, RoutedEventArgs e)
        {
            isGrayScale = !isGrayScale; // ganz normaler switch für den grayscale mode
            btnConvertVideoToGray.Content = isGrayScale ? "Gray Scale [ON]" : "Gray Scale [OFF]"; // sets the button content to "Gray Scale [OFF]" if the grayscale mode is off
            if (isCanny == true)
            {
                isCanny = false;
                btnCannyEdge.Content = "Canny Edge [OFF]";
            }

        }

        private void btnCannyEdge_Click(object sender, RoutedEventArgs e)
        {
            isCanny = !isCanny;
            btnCannyEdge.Content = isCanny ? "Canny Edge [ON]" : "Canny Edge [OFF]"; // sets the button content to "Canny Edge [OFF]" if the canny edge mode is off
            if (isGrayScale == true)
            {
                isGrayScale = false;
                btnConvertVideoToGray.Content = "Gray Scale [OFF]";
            }
            
        }
    }
}