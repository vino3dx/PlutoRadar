namespace TUIO;

public interface TuioListener
{
	void addTuioObject(TuioObject tobj);

	void updateTuioObject(TuioObject tobj);

	void removeTuioObject(TuioObject tobj);

	void addTuioCursor(TuioCursor tcur);

	void updateTuioCursor(TuioCursor tcur);

	void removeTuioCursor(TuioCursor tcur);

	void addTuioBlob(TuioBlob tblb);

	void updateTuioBlob(TuioBlob tblb);

	void removeTuioBlob(TuioBlob tblb);

	void refresh(TuioTime ftime);
}
